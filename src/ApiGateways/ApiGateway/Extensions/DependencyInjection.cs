using Microsoft.AspNetCore.Authentication.JwtBearer;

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

            services.AddCors(options =>
            {
                options.AddPolicy(
                    "customPolicy",
                    b =>
                    {
                        b.AllowAnyHeader()
                            .AllowAnyMethod()
                            .AllowCredentials()
                            .WithOrigins(config["ClientApp"]!.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
                    }
                );
                options.AddPolicy("aiPublic", b =>
                {
                    b.AllowAnyHeader()
                     .AllowAnyMethod()
                     .SetIsOriginAllowed(_ => true);
                });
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
