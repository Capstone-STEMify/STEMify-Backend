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
                            .WithOrigins(config["ClientApp"]!);
                    }
                );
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
                    options.TokenValidationParameters.ValidIssuer = config["Issuer"];
                });

            return services;
        }
    }
}
