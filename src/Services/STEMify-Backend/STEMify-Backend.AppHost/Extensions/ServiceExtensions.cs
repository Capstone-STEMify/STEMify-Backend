using Microsoft.Extensions.Hosting;
using Projects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace STEMifyBackend.AppHost.Extensions
{
    public static class ServiceExtensions
{
        public static IDistributedApplicationBuilder AddApplicationServices(this IDistributedApplicationBuilder builder)
        {
            var postgres = builder.AddPostgres("stemify-postgres");

            var identityDb = postgres.AddDatabase("stemifyidentity");

            var classroomDb = postgres.AddDatabase("stemifyclassroom");

            var resourceDb = postgres.AddDatabase("stemifyresource");

            var notificationDb = postgres.AddDatabase("stemifynotification");

            var productDb = postgres.AddDatabase("stemifyproduct");

            var orderDb = postgres.AddDatabase("stemifyorder");
            var paymentDb = postgres.AddDatabase("stemifypayment");

            var cartDb = postgres.AddDatabase("stemifycart");

            var hangfireDb = postgres.AddDatabase("stemifyhangfire");

            // // Add pgAdmin for database administration (Production)
            // var pgAdmin = builder
            //     .AddContainer("pgadmin", "dpage/pgadmin4")
            //     .WithHttpEndpoint(targetPort: 5050, name: "http")
            //     .WithExternalHttpEndpoints()
            //     .WithEnvironment("PGADMIN_DEFAULT_EMAIL", "admin@stemify.com")
            //     .WithEnvironment("PGADMIN_DEFAULT_PASSWORD", Environment.GetEnvironmentVariable("PGADMIN_PASSWORD") ?? "admin")
            //     .WithEnvironment("PGADMIN_CONFIG_SERVER_MODE", "False")
            //     .WithEnvironment("PGADMIN_CONFIG_MASTER_PASSWORD_REQUIRED", "False")
            //     .WithEnvironment("PGADMIN_LISTEN_PORT", "5050")
            //     .WaitFor(postgres);

            // Add RabbitMQ for messaging (required for Payment Service Saga pattern)
            var rabbitmq = builder.AddRabbitMQ("messaging")
                .WithManagementPlugin(); 

            // External observability stack (production)
            var prometheus = builder.AddContainer("prometheus", "prom/prometheus", "v3.5.0")
                .WithBindMount("../../../../config/prometheus", "/etc/prometheus", isReadOnly: true)
                .WithArgs(
                    "--web.enable-otlp-receiver", 
                    "--config.file=/etc/prometheus/prometheus.yml",
                    "--storage.tsdb.retention.time=15d",
                    "--storage.tsdb.retention.size=10GB"
                )
                .WithHttpEndpoint(targetPort: 9090, name: "http");

            // Add AlertManager for alerting
            var alertmanager = builder.AddContainer("alertmanager", "prom/alertmanager", "v0.27.0")
                .WithBindMount("../../../../config/alertmanager", "/etc/alertmanager", isReadOnly: true)
                .WithArgs("--config.file=/etc/alertmanager/alertmanager.yml", "--storage.path=/alertmanager")
                .WithHttpEndpoint(targetPort: 9093, name: "http");

            var grafana = builder.AddContainer("grafana", "grafana/grafana")
                                 .WithBindMount("../../../../config/grafana/config", "/etc/grafana", isReadOnly: true)
                                 .WithBindMount("../../../../config/grafana/dashboards", "/var/lib/grafana/dashboards", isReadOnly: true)
                                 .WithEnvironment("PROMETHEUS_ENDPOINT", prometheus.GetEndpoint("http"))
                                 .WithHttpEndpoint(targetPort: 3000, name: "http");

            // OpenTelemetry Collector configuration based on environment
            var configFile = builder.Environment.IsDevelopment() 
                ? "../../../../config/otelcollector/config.dev.yaml"
                : "../../../../config/otelcollector/config.yaml";

            builder.AddOpenTelemetryCollector("otelcollector", configFile)
                   .WithEnvironment("PROMETHEUS_ENDPOINT", $"{prometheus.GetEndpoint("http")}/api/v1/otlp")
                   .WithEnvironment("ALERTMANAGER_ENDPOINT", alertmanager.GetEndpoint("http"));



            var pgAdmin = builder.Environment.IsProduction()
                ? builder
                    .AddContainer("pgadmin", "dpage/pgadmin4:8.10")
                    .WithHttpEndpoint(targetPort: 5050, name: "pgadmin-http")
                    .WithExternalHttpEndpoints()
                    .WithEnvironment("PGADMIN_DEFAULT_EMAIL", "admin@stemify.com")
                    .WithEnvironment(
                        "PGADMIN_DEFAULT_PASSWORD",
                        Environment.GetEnvironmentVariable("PGADMIN_PASSWORD") ?? "admin"
                    )
                    .WithEnvironment("PGADMIN_CONFIG_SERVER_MODE", "False")
                    .WithEnvironment("PGADMIN_CONFIG_MASTER_PASSWORD_REQUIRED", "False")
                    .WithEnvironment("PGADMIN_LISTEN_PORT", "5050")
                    .WithEnvironment("PGADMIN_CONFIG_CHECK_EMAIL_DELIVERABILITY", "False")
                    .WithEnvironment("GUNICORN_TIMEOUT", "120")
                    .WaitFor(postgres)
                : postgres.WithPgAdmin(x =>
                {
                    x.WithHttpEndpoint(targetPort: 5050, name: "pgadmin-dev");
                    x.WithExternalHttpEndpoints();
                    x.WithEnvironment("PGADMIN_CONFIG_CHECK_EMAIL_DELIVERABILITY", "False");
                    x.WithEnvironment("GUNICORN_TIMEOUT", "120");
                });

            var identityService = builder
                .AddProject<Projects.Identity_Web>("identity")
                .WithExternalHttpEndpoints()
                .WithReference(identityDb)
                .WithReference(rabbitmq)
                .WaitFor(postgres) 
                .WaitFor(identityDb)
                .WaitFor(rabbitmq) 
                .WithEnvironment("GRAFANA_URL", grafana.GetEndpoint("http"))
                .WithEnvironment("Observability__ExternalStackEnabled", "true"); 

            var identityApiService = builder
                .AddProject<Projects.Identity_API>("identity-api")
                .WithExternalHttpEndpoints()
                .WithReference(identityDb)
                .WithReference(identityService)
                .WithReference(rabbitmq) 
                .WaitFor(postgres)
                .WaitFor(identityDb)
                .WaitFor(identityService)
                .WaitFor(rabbitmq)
                .WithEnvironment("GRAFANA_URL", grafana.GetEndpoint("http"))
                .WithEnvironment("Observability__ExternalStackEnabled", "true");

            builder
                .AddProject<Projects.Saga_Orchestrator>("saga-orchestrator")
                .WithReference(identityService)
                .WithReference(rabbitmq)
                .WaitFor(identityService)
                .WaitFor(rabbitmq)
                .WithEnvironment("GRAFANA_URL", grafana.GetEndpoint("http"))
                .WithEnvironment("Observability__ExternalStackEnabled", "true");

            var classroomService = builder
                .AddProject<Projects.Classroom_API>("classroom-api")
                .WithExternalHttpEndpoints()
                .WithReference(classroomDb)
                .WithReference(rabbitmq)
                .WaitFor(postgres)
                .WaitFor(classroomDb)
                .WaitFor(rabbitmq)
                .WithEnvironment("GRAFANA_URL", grafana.GetEndpoint("http"))
                .WithEnvironment("Observability__ExternalStackEnabled", "true");

            var resourceApiService = builder
                .AddProject<Projects.Resource_API>("resource-api")
                .WithExternalHttpEndpoints()
                .WithReference(resourceDb)
                .WithReference(rabbitmq)
                .WaitFor(postgres)
                .WaitFor(resourceDb)
                .WaitFor(rabbitmq)
                .WithEnvironment("GRAFANA_URL", grafana.GetEndpoint("http"))
                .WithEnvironment("Observability__ExternalStackEnabled", "true");

            var notificationApiService = builder
                .AddProject<Projects.Notification_API>("notification-api")
                .WithExternalHttpEndpoints()
                .WithReference(notificationDb)
                .WithReference(rabbitmq)
                .WaitFor(postgres)
                .WaitFor(notificationDb)
                .WaitFor(rabbitmq)
                .WithEnvironment("GRAFANA_URL", grafana.GetEndpoint("http"))
                .WithEnvironment("Observability__ExternalStackEnabled", "true");

            var productApiService = builder
                .AddProject<Projects.Product_API>("product-api")
                .WithExternalHttpEndpoints()
                .WithReference(productDb)
                .WithReference(rabbitmq)
                .WaitFor(postgres)
                .WaitFor(productDb)
                .WaitFor(rabbitmq)
                .WithEnvironment("GRAFANA_URL", grafana.GetEndpoint("http"))
                .WithEnvironment("Observability__ExternalStackEnabled", "true");

            var orderApiService = builder
                .AddProject<Projects.Order_API>("order-api")
                .WithExternalHttpEndpoints()
                .WithReference(orderDb)
                .WithReference(rabbitmq)
                .WaitFor(postgres)
                .WaitFor(orderDb)
                .WaitFor(rabbitmq)
                .WithEnvironment("GRAFANA_URL", grafana.GetEndpoint("http"))
                .WithEnvironment("Observability__ExternalStackEnabled", "true");

            var paymentApiService = builder
                .AddProject<Projects.Payment_API>("payment-api")
                .WithExternalHttpEndpoints()
                .WithReference(paymentDb)
                .WithReference(rabbitmq)
                .WaitFor(postgres)
                .WaitFor(paymentDb)
                .WaitFor(rabbitmq)
                .WithEnvironment("GRAFANA_URL", grafana.GetEndpoint("http"))
                .WithEnvironment("Observability__ExternalStackEnabled", "true");

            var cartApiService = builder
                .AddProject<Projects.Cart_API>("cart-api")
                .WithExternalHttpEndpoints()
                .WithReference(cartDb)
                .WithReference(rabbitmq)
                .WaitFor(postgres)
                .WaitFor(cartDb)
                .WaitFor(rabbitmq)
                .WithEnvironment("GRAFANA_URL", grafana.GetEndpoint("http"))
                .WithEnvironment("Observability__ExternalStackEnabled", "true");

            var emulatorApiService = builder
                .AddProject<Projects.Emulator_API>("emulator-api")
                .WithExternalHttpEndpoints()
                .WithEnvironment("GRAFANA_URL", grafana.GetEndpoint("http"))
                .WithEnvironment("Observability__ExternalStackEnabled", "true");

            var hangfireApiService = builder
                .AddProject<Projects.Hangfire_API>("hangfire-api")
                .WithExternalHttpEndpoints()
                .WithReference(hangfireDb)
                .WithReference(identityDb)
                .WithReference(orderDb)
                .WithReference(rabbitmq)
                .WaitFor(postgres)
                .WaitFor(hangfireDb)
                .WaitFor(identityDb)
                .WaitFor(orderDb)
                .WaitFor(rabbitmq)
                .WithEnvironment("GRAFANA_URL", grafana.GetEndpoint("http"))
                .WithEnvironment("Observability__ExternalStackEnabled", "true");

            var apiGateway = builder
                .AddProject<Projects.ApiGateway>("apigateway")
                .WithExternalHttpEndpoints()
                .WithReference(identityService)
                //    .WithReference(identityApiService)
                .WithReference(classroomService)
                .WithReference(resourceApiService)
                .WithReference(notificationApiService)
                .WithReference(emulatorApiService)
                .WaitFor(identityService)
                .WaitFor(resourceApiService)
                .WaitFor(classroomService)
                .WaitFor(notificationApiService)
                .WaitFor(productApiService)
                .WaitFor(orderApiService)
                .WaitFor(cartApiService)
                .WaitFor(emulatorApiService)
                .WaitFor(paymentApiService)
                .WithEnvironment("GRAFANA_URL", grafana.GetEndpoint("http"))
                .WithEnvironment("Observability__ExternalStackEnabled", "true");

            return builder;
        }
        }
}
