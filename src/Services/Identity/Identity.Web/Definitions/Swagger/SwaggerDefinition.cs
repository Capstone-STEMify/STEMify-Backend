using Microsoft.OpenApi.Models;

namespace Identity.Web.Definitions.Swagger;

/// <summary>
/// Swagger definition
/// </summary>
public class SwaggerDefinition : Definition
{
	/// <summary>
	/// Configure services
	/// </summary>
	/// <param name="services"></param>
	/// <param name="builder"></param>
	public override void ConfigureServices(IServiceCollection services, WebApplicationBuilder builder)
	{
		services.AddEndpointsApiExplorer();
		services.AddSwaggerGen(options =>
		{
			options.SwaggerDoc("v1", new OpenApiInfo
			{
				Title = "STEMify Identity API",
				Version = "v1",
				Description = "Identity Server with OpenIddict for STEMify platform"
			});

			// Add OAuth2 configuration for Swagger
			options.AddSecurityDefinition("oauth2", new OpenApiSecurityScheme
			{
				Type = SecuritySchemeType.OAuth2,
				Flows = new OpenApiOAuthFlows
				{
					AuthorizationCode = new OpenApiOAuthFlow
					{
						AuthorizationUrl = new Uri("/connect/authorize", UriKind.Relative),
						TokenUrl = new Uri("/connect/token", UriKind.Relative),
						Scopes = new Dictionary<string, string>
						{
							{ "openid", "OpenID Connect" },
							{ "profile", "User profile" },
							{ "email", "User email" },
							{ "api", "API access" }
						}
					}
				}
			});

			options.AddSecurityRequirement(new OpenApiSecurityRequirement
			{
				{
					new OpenApiSecurityScheme
					{
						Reference = new OpenApiReference
						{
							Type = ReferenceType.SecurityScheme,
							Id = "oauth2"
						}
					},
					new[] { "openid", "profile", "email", "api" }
				}
			});
		});
	}

	/// <summary>
	/// Configure application
	/// </summary>
	/// <param name="app"></param>
	public override void ConfigureApplication(WebApplication app)
	{
		if (app.Environment.IsDevelopment())
		{
			app.UseSwagger();
			app.UseSwaggerUI(options =>
			{
				options.SwaggerEndpoint("/swagger/v1/swagger.json", "STEMify Identity API V1");
				options.OAuthClientId("swagger-ui");
				options.OAuthUsePkce();
				options.OAuthScopes("openid", "profile", "email", "api");
			});
		}
	}

	public override int Order => 10;
}