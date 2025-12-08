using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;

namespace ApiGateway.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApiServices(
            this IServiceCollection services,
            IConfiguration config
        )
        {
            // Change routing urls to lowercase
            services.AddRouting(opt => opt.LowercaseUrls = true);
            var clientApps = config["ClientApp"]?
          .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
          ?? Array.Empty<string>();

            var microbitApp = config["MicrobitApp"];

            var origins = clientApps
                .Concat(string.IsNullOrWhiteSpace(microbitApp)
                    ? Array.Empty<string>()
                    : new[] { microbitApp });
           services.AddCors(options =>
            {
                options.AddPolicy(
                    "customPolicy",
                    b =>
                    {
                         var clientApps = config["ClientApp"]?
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            ?? Array.Empty<string>();

        var microbitApp = config["MicrobitApp"];

        var origins = clientApps
            .Concat(string.IsNullOrWhiteSpace(microbitApp) 
                ? Array.Empty<string>() 
                : new[] { microbitApp })
            .ToArray();
                        b.AllowAnyHeader()
                            .AllowAnyMethod()
                            .AllowCredentials()
                            .WithOrigins(origins);
                    }
                );
                // options.AddPolicy("aiPublic", b =>
                // {
                //     b.AllowAnyHeader()
                //      .AllowAnyMethod()
                //      .SetIsOriginAllowed(_ => true);
                // });
            });

            // Add service for authentication
            services
                .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.Authority = config["IdentityServiceUrl"];
                    options.RequireHttpsMetadata = false;
                    options.TokenValidationParameters.ValidateAudience = false;
                    options.TokenValidationParameters.NameClaimType = "username";
                    options.TokenValidationParameters.RoleClaimType = "platform_role";
                    options.TokenValidationParameters.ValidIssuer = config["Issuer"];
                    
                    options.RefreshInterval = TimeSpan.FromHours(1);
                    options.AutomaticRefreshInterval = TimeSpan.FromHours(1);
                    
                    options.Events = new JwtBearerEvents
                    {
                        OnAuthenticationFailed = context =>
                        {
                            var logger = context.HttpContext.RequestServices
                                .GetService<ILogger<JwtBearerEvents>>();
                            logger?.LogWarning(
                                "JWT Authentication failed: {Error}",
                                context.Exception.Message
                            );
                            return Task.CompletedTask;
                        },
                        OnTokenValidated = context =>
                        {
                            var logger = context.HttpContext.RequestServices
                                .GetService<ILogger<JwtBearerEvents>>();
                            logger?.LogDebug(
                                "JWT Token validated for user: {User}",
                                context.Principal?.Identity?.Name
                            );
                            return Task.CompletedTask;
                        },
                        OnChallenge = context =>
                        {
                            var logger = context.HttpContext.RequestServices
                                .GetService<ILogger<JwtBearerEvents>>();
                            logger?.LogWarning(
                                "JWT Challenge triggered: {Error}, {ErrorDescription}",
                                context.Error,
                                context.ErrorDescription
                            );
                            return Task.CompletedTask;
                        }
                    };
                });

            // Add Swagger/OpenAPI support
            //services.AddSwaggerGen(c =>
            //{
            //    // Add Bearer token support
            //    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            //    {
            //        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
            //        Name = "Authorization",
            //        In = ParameterLocation.Header,
            //        Type = SecuritySchemeType.Http,
            //        Scheme = "bearer",
            //        BearerFormat = "JWT"
            //    });

            //    // Add security scheme in OpenAPI
            //    c.AddSecurityRequirement(new OpenApiSecurityRequirement
            //    {
            //        {
            //            new OpenApiSecurityScheme
            //            {
            //                Reference = new OpenApiReference
            //                {
            //                    Type = ReferenceType.SecurityScheme,
            //                    Id = "Bearer"
            //                }
            //            },
            //            new string[] {}
            //        }
            //    });
            //});

            return services;
        }
    }
}
