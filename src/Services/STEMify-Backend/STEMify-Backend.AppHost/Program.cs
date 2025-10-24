using Microsoft.Extensions.Hosting;

var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("stemify-postgres");

var identityDb = postgres.AddDatabase("stemifyidentity");

var classroomDb = postgres.AddDatabase("stemifyclassroom");

var resourceDb = postgres.AddDatabase("stemifyresource");

var notificationDb = postgres.AddDatabase("stemifynotification");

var productDb = postgres.AddDatabase("stemifyproduct");

var orderDb = postgres.AddDatabase("stemifyorder");
var paymentDb = postgres.AddDatabase("stemifypayment");

var cartDb = postgres.AddDatabase("stemifycart");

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
    .WithManagementPlugin(); // Adds management UI at http://localhost:15672 (guest/guest)

// External observability stack (production)
// var prometheus = builder.AddContainer("prometheus", "prom/prometheus")
//     .WithBindMount("../infrastructure/configs/prometheus.yml", "/etc/prometheus/prometheus.yml")
//     .WithEndpoint(port: 9090, targetPort: 9090, name: "prometheus-ui");

// var grafana = builder.AddContainer("grafana", "grafana/grafana")
//     .WithBindMount("../infrastructure/configs/grafana", "/etc/grafana/provisioning")
//     .WithEndpoint(port: 3000, targetPort: 3000, name: "grafana-ui")
//     .WithEnvironment("GF_SECURITY_ADMIN_PASSWORD", "admin");

// var jaeger = builder.AddContainer("jaeger", "jaegertracing/all-in-one")
//     .WithEndpoint(port: 16686, targetPort: 16686, name: "jaeger-ui")
//     .WithEndpoint(port: 14268, targetPort: 14268, name: "jaeger-collector");

// var elasticsearch = builder.AddElasticsearch("elasticsearch")
//     .WithDataVolume()
//     .WithEnvironment("discovery.type", "single-node");

// var kibana = builder.AddContainer("kibana", "docker.elastic.co/kibana/kibana:8.11.0")
//     .WithReference(elasticsearch)
//     .WithEndpoint(port: 5601, targetPort: 5601, name: "kibana-ui")
//     .WithEnvironment("ELASTICSEARCH_HOSTS", elasticsearch.GetEndpoint("http"));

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
    .WaitFor(postgres) // Wait for PostgreSQL container first
    .WaitFor(identityDb);

var identityApiService = builder
    .AddProject<Projects.Identity_API>("identity-api")
    .WithExternalHttpEndpoints()
    .WithReference(identityDb)
    .WithReference(identityService)
    .WaitFor(postgres)
    .WaitFor(identityDb)
    .WaitFor(identityService);

builder
    .AddProject<Projects.Saga_Orchestrator>("saga-orchestrator")
    .WithReference(identityService)
    .WithReference(rabbitmq)
    .WaitFor(identityService)
    .WaitFor(rabbitmq);

var classroomService = builder
    .AddProject<Projects.Classroom_API>("classroom-api")
    .WithExternalHttpEndpoints()
    .WithReference(classroomDb)
    .WithReference(rabbitmq)
    .WaitFor(postgres)
    .WaitFor(classroomDb)
    .WaitFor(rabbitmq);

var resourceApiService = builder
    .AddProject<Projects.Resource_API>("resource-api")
    .WithExternalHttpEndpoints()
    .WithReference(resourceDb)
    .WithReference(rabbitmq)
    .WaitFor(postgres)
    .WaitFor(resourceDb)
    .WaitFor(rabbitmq);

var notificationApiService = builder
    .AddProject<Projects.Notification_API>("notification-api")
    .WithExternalHttpEndpoints()
    .WithReference(notificationDb)
    .WithReference(rabbitmq)
    .WaitFor(postgres)
    .WaitFor(notificationDb)
    .WaitFor(rabbitmq);

var productApiService = builder
    .AddProject<Projects.Product_API>("product-api")
    .WithExternalHttpEndpoints()
    .WithReference(productDb)
    .WithReference(rabbitmq)
    .WaitFor(postgres)
    .WaitFor(productDb)
    .WaitFor(rabbitmq);

var orderApiService = builder
    .AddProject<Projects.Order_API>("order-api")
    .WithExternalHttpEndpoints()
    .WithReference(orderDb)
    .WithReference(rabbitmq)
    .WaitFor(postgres)
    .WaitFor(orderDb)
    .WaitFor(rabbitmq);

var paymentApiService = builder
    .AddProject<Projects.Payment_API>("payment-api")
    .WithExternalHttpEndpoints()
    .WithReference(paymentDb)
    .WithReference(rabbitmq)
    .WaitFor(postgres)
    .WaitFor(paymentDb)
    .WaitFor(rabbitmq);

var cartApiService = builder
    .AddProject<Projects.Cart_API>("cart-api")
    .WithExternalHttpEndpoints()
    .WithReference(cartDb)
    .WithReference(rabbitmq)
    .WaitFor(postgres)
    .WaitFor(cartDb)
    .WaitFor(rabbitmq);

// Emulator API (gRPC+REST via transcoding)
var emulatorApiService = builder
    .AddProject<Projects.Emulator_API>("emulator-api")
    .WithExternalHttpEndpoints();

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
    .WaitFor(identityApiService)
    .WaitFor(resourceApiService)
    .WaitFor(classroomService)
    .WaitFor(notificationApiService)
    .WaitFor(productApiService)
    .WaitFor(orderApiService)
    .WaitFor(cartApiService)
    .WaitFor(emulatorApiService)
    .WaitFor(paymentApiService);

builder.Build().Run();
