using Classroom.API.Consumers;
using IdentityModel;
using Infrastructure.Middlewares;
using MassTransit;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace Classroom.API.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApiServices(
            this IServiceCollection services,
            IConfiguration config
        )
        {
            services.AddDataProtection();

            // Change routing urls to lowercase
            services.AddRouting(opt => opt.LowercaseUrls = true);

            // Add authentication scheme with identity service
            services
                .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.Authority = config["IdentityServiceUrl"];
                    options.RequireHttpsMetadata = false;
                    options.TokenValidationParameters.ValidateAudience = false;
                    options.TokenValidationParameters.NameClaimType = "userId";
                    options.TokenValidationParameters.NameClaimType = "username";
                    options.TokenValidationParameters.NameClaimType = JwtClaimTypes.Name;
                    options.TokenValidationParameters.NameClaimType = JwtClaimTypes.Email;
                    options.TokenValidationParameters.NameClaimType = JwtClaimTypes.Role;
                });

            // Add Grpc
            services.AddGrpc(options =>
            {
                options.Interceptors.Add<GrpcExceptionInterceptor>();
            });

            // Configure MassTransit
            services.AddMassTransit(x =>
            {
                // Add contract created consumer
                x.AddConsumersFromNamespaceContaining<StudentCreatedConsumer>();

                // Set endpoint for the exchange
                x.SetEndpointNameFormatter(new KebabCaseEndpointNameFormatter("classroom", false));

                x.UsingRabbitMq(
                    (context, cfg) =>
                    {
                        cfg.Host(
                            new Uri(config["RabbitMq:Url"] ?? "amqp://guest:guest@localhost:5672")
                        );

                        // cfg.Host(
                        //     config["RabbitMq:Host"],
                        //     "/",
                        //     h =>
                        //     {
                        //         h.Username(config.GetValue("RabbitMQ:Username", "guest"));
                        //         h.Password(config.GetValue("RabbitMQ:Password", "guest"));
                        //     }
                        // );

                        cfg.ReceiveEndpoint(
                            "classroom-student-created",
                            e =>
                            {
                                // Retry consume company created failed
                                e.UseMessageRetry(r => r.Interval(5, 5));

                                e.ConfigureConsumer<StudentCreatedConsumer>(context);
                            }
                        );

                        cfg.ConfigureEndpoints(context);
                    }
                );
            });

            return services;
        }
    }
}
