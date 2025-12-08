using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Interfaces.Grpc;
using Identity.Application.Common.Interfaces.Repositories;
using Identity.Application.Common.Interfaces.Services;
using Identity.Application.Extensions;
using Identity.Application.Services;
using Identity.Domain.Entities;
using Identity.Infrastructure.Data;
using Identity.Infrastructure.Data.Seeders;
using Identity.Infrastructure.Grpc;
using Identity.Infrastructure.Identity;
using Identity.Infrastructure.Repositories;
using Identity.Infrastructure.Services;
using Identity.Infrastructure.BackgroundServices;
using Identity.Infrastructure.BackgroundServices.Consumers;
using MassTransit;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Sieve.Services;
using static OpenIddict.Abstractions.OpenIddictConstants;
using IdentityIEmailService = Identity.Application.Common.Interfaces.Services.IEmailService;
using Infrastructure.Extensions;
using Shared.Protos.Order;
using System.Threading.Tasks.Sources;

namespace Identity.Infrastructure;

/// <summary>
/// Infrastructure layer dependency injection configuration
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration,
        bool enableConsumers = true
    )
    {
        // Ensure DbContext is registered before Infrastructure services
        // This is critical for IdentityUnitOfWork dependency injection
        EnsureDbContextRegistered(services, configuration);

        // Register Application layer services
        services.AddApplicationServices();

        // New clean architecture seeding implementation
        services.AddScoped<IRoleSeeder, RoleSeeder>();
        services.AddScoped<IUserSeeder, UserSeeder>();
        services.AddScoped<IOAuthSeeder, OAuthSeeder>();
        services.AddScoped<IGroupSeeder, GroupSeeder>();
        services.AddScoped<IOrganizationUserSeeder, OrganizationUserSeeder>();

        // Register all seeding strategies
        services.AddScoped<ISeedingStrategy>(provider =>
            provider.GetRequiredService<IRoleSeeder>()
        );
        services.AddScoped<ISeedingStrategy>(provider =>
            provider.GetRequiredService<IUserSeeder>()
        );
        services.AddScoped<ISeedingStrategy>(provider =>
            provider.GetRequiredService<IOAuthSeeder>()
        );
        services.AddScoped<ISeedingStrategy>(provider =>
            provider.GetRequiredService<IGroupSeeder>()
        );
        services.AddScoped<ISeedingStrategy>(provider =>
            provider.GetRequiredService<IOrganizationUserSeeder>()
        );

        // Register the main data seeder service
        services.AddScoped<IDataSeeder, DataSeederService>();

        // Sieve for filtering, sorting, and pagination
        services.AddScoped<ISieveProcessor, SieveProcessor>();

        // Domain Events
        // services.AddScoped<IDomainEventsAccessor, DomainEventsAccessor>();
        // services.AddScoped<IDomainEventPublisher, DomainEventPublisher>();

        // Unit of Work & Repository Pattern
        // services.AddScoped<IEfUnitOfWork<ApplicationDbContext>, EfUnitOfWork<ApplicationDbContext>>();
        services.AddScoped<IIdentityUnitOfWork, IdentityUnitOfWork>();

        services
            .AddIdentity<ApplicationUser, ApplicationRole>(options =>
            {
                options.Password.RequiredLength = 6;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = false;
                options.User.RequireUniqueEmail = true;
                options.SignIn.RequireConfirmedEmail = false;
            })
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        // OpenIddict Configuration
        services
            .AddOpenIddict()
            .AddCore(options =>
            {
                options
                    .UseEntityFrameworkCore()
                    .UseDbContext<ApplicationDbContext>()
                    .ReplaceDefaultEntities<Guid>();
            })
            .AddServer(options =>
            {
                options.SetIssuer(
                    new Uri(configuration["OpenIddict:Issuer"] ?? "https://localhost:7131")
                );
                options
                    .SetAuthorizationEndpointUris("/connect/authorize")
                    .SetTokenEndpointUris("/connect/token")
                    .SetUserInfoEndpointUris("/connect/userinfo")
                    .SetEndSessionEndpointUris("/connect/logout")
                    .SetIntrospectionEndpointUris("/connect/introspect");

                options
                    .AllowAuthorizationCodeFlow()
                    .AllowClientCredentialsFlow()
                    .AllowRefreshTokenFlow()
                    .AllowPasswordFlow();

                options.RegisterScopes(Scopes.Email, Scopes.Profile, Scopes.Roles, Scopes.OfflineAccess );
                options.IgnoreScopePermissions();
                options.RequireProofKeyForCodeExchange();

                options.SetAccessTokenLifetime(TimeSpan.FromDays(10));

                options.AddDevelopmentEncryptionCertificate().AddDevelopmentSigningCertificate();
               
                options
                    .UseAspNetCore()
                    .DisableTransportSecurityRequirement()
                    .EnableAuthorizationEndpointPassthrough()
                    .EnableTokenEndpointPassthrough()
                    .EnableUserInfoEndpointPassthrough()
                    .EnableEndSessionEndpointPassthrough();

                options.DisableAccessTokenEncryption();
            })
            .AddValidation(options =>
            {
                options.UseLocalServer();
                options.UseAspNetCore();
            });

        // Authentication & Authorization
        var authenticationBuilder = services
            .AddAuthentication()
            .AddCookie(options =>
            {
                options.LoginPath = "/Account/Login";
                options.LogoutPath = "/Account/Logout";
                options.AccessDeniedPath = "/Account/AccessDenied";
                options.ReturnUrlParameter = "returnUrl";

                options.Cookie.HttpOnly = true;

                options.Cookie.SameSite = SameSiteMode.None;

                options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
            });

        // Google Authentication Configuration (conditionally register only when configured)
        var googleAuthSection = configuration.GetSection("Authentication:Google");
        var googleClientId = googleAuthSection["ClientId"];
        var googleClientSecret = googleAuthSection["ClientSecret"];
        if (!string.IsNullOrWhiteSpace(googleClientId) && !string.IsNullOrWhiteSpace(googleClientSecret))
        {
            authenticationBuilder.AddGoogle(googleOptions =>
            {
                googleOptions.ClientId = googleClientId;
                googleOptions.ClientSecret = googleClientSecret;
                googleOptions.SaveTokens = true;

                // Request additional scopes for user information
                googleOptions.Scope.Add("profile");
                googleOptions.Scope.Add("email");

                // Map claims from Google to ASP.NET Identity claims
                googleOptions.ClaimActions.MapJsonKey("urn:google:picture", "picture", "url");
                googleOptions.ClaimActions.MapJsonKey("urn:google:locale", "locale", "string");
            });
        }
        services.AddAuthorization();

        // Infrastructure Services
        services.AddScoped<IIdentityService, IdentityService>();
        services.AddScoped<IOpenIddictService, OpenIddictService>();
        services.AddScoped<IAuthorizationProcessingService, AuthorizationProcessingService>();
        services.AddScoped<ITokenExchangeService, TokenExchangeService>();
        services.AddScoped<IInvitationEmailService,InvitationEmailService>();
        services.AddScoped<IOrganizationUserLicenseProjectionService, OrganizationUserLicenseProjectionService>();

        // External Authentication Services
        services.AddScoped<IExternalAuthenticationService, GoogleAuthenticationService>();

        // OAuth Services 
        services.AddSingleton<IOAuthStateService, OAuthStateService>();
        services.AddScoped<IGoogleOAuthService, GoogleOAuthService>();
        services.AddHttpClient("GoogleOAuth");
        // Configure shared email service with mapped configuration
        // Configure email settings using strongly-typed configuration
        services.Configure<global::Infrastructure.Configurations.SMTPEmailSetting>(configuration.GetSection("EmailSettings"));

        var check = configuration.GetSection("EmailSettings");

        // Register shared email services with concrete implementation
        services.AddSingleton<Contracts.Configurations.IEmailSettings>(provider =>
        {
            var settings = provider.GetRequiredService<IOptions<global::Infrastructure.Configurations.SMTPEmailSetting>>().Value;
            return settings; // SMTPEmailSetting implements IEmailSettings
        });

        // Fix: Register IOptions<IEmailSettings> for shared EmailService constructor
        services.AddSingleton<IOptions<Contracts.Configurations.IEmailSettings>>(provider =>
        {
            var concreteSettings = provider.GetRequiredService<IOptions<global::Infrastructure.Configurations.SMTPEmailSetting>>();
            return Options.Create<Contracts.Configurations.IEmailSettings>(concreteSettings.Value);
        });

        services.AddSingleton<Contracts.Abstractions.Services.IEmailTemplateService, global::Infrastructure.Services.EmailTemplateService>();
        services.AddScoped<Contracts.Abstractions.Services.IEmailService, global::Infrastructure.Services.EmailService>();

        services.AddScoped<IdentityIEmailService, IdentityEmailServiceAdapter>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IJobRoleRepository, JobRoleRepository>();
        services.AddScoped<IContactRepository, ContactRepository>();

        // Bulk provisioning repositories
        services.AddScoped<IBulkImportJobRepository, BulkImportJobRepository>();
        services.AddScoped<IInvitationRepository, InvitationRepository>();
        services.AddScoped<IOrganizationUserRepository, OrganizationUserRepository>();
        services.AddScoped<IOrganizationUserLicenseReadRepository, OrganizationUserLicenseReadRepository>();
        services.AddScoped<IGroupRepository, GroupRepository>();

        // CSV Parser Service
        services.AddScoped<ICsvParserService, CsvParserService>();

        // MassTransit Configuration for Event-Driven Architecture
       if (enableConsumers)
        {
            AddMassTransitConfiguration(services, configuration, enableConsumers);
        }

        // Background Services
       if (enableConsumers)
        {
            services.AddHostedService<ExpiredInvitationCleanupService>();
        }
        
        services.AddScoped<IIdentityUnitOfWork, IdentityUnitOfWork>();
        services.AddScoped<IOpenIddictConfigurationService, OpenIddictConfigurationService>();
       services.AddPollyResilience(configuration);

        // gRPC Clients
        AddGrpcClients(services, configuration);
        return services;
    }

    private static void AddMassTransitConfiguration(
        IServiceCollection services,
        IConfiguration configuration,
        bool enableConsumers)
    {
        services.AddMassTransit(x =>
        {
         
            if (enableConsumers)
            {
                x.AddConsumer<BulkInviteRequestedEventConsumer>();
                x.AddConsumer<InvitationAcceptedEventConsumer>();
                x.AddConsumer<BulkImportJobCompletedEventConsumer>();
                
                x.AddConsumer<LicenseAssignmentActivatedEventConsumer>();
                x.AddConsumer<LicenseAssignmentRevokedEventConsumer>();
                x.AddConsumer<LicenseAssignmentCreatedEventConsumer>();
                x.AddConsumer<LicenseAssignmentDeletedEventConsumer>();
            }

            x.AddEntityFrameworkOutbox<ApplicationDbContext>(o =>
            {
                o.QueryDelay = TimeSpan.FromSeconds(10);
                o.UsePostgres();
                o.UseBusOutbox();
            });

            // Configure RabbitMQ
            x.UsingRabbitMq((context, cfg) =>
            {
                var connectionString = configuration.GetConnectionString("messaging")
                    ?? configuration["RabbitMq:Url"]
                    ?? configuration["RabbitMQ:ConnectionString"];

                if (!string.IsNullOrEmpty(connectionString))
                {
                    // Use connection string (Aspire or full URI format)
                    cfg.Host(new Uri(connectionString));
                }
                else
                {
                    // Fallback to individual configuration values (backward compatibility)
                    var rabbitMqSection = configuration.GetSection("RabbitMQ");
                    var host = rabbitMqSection["Host"] ?? "localhost";
                    var port = rabbitMqSection.GetValue<ushort>("Port", 5672);
                    var username = rabbitMqSection["Username"] ?? "guest";
                    var password = rabbitMqSection["Password"] ?? "guest";
                    var virtualHost = rabbitMqSection["VirtualHost"] ?? "/";

                    cfg.Host(host, port, virtualHost, h =>
                    {
                        h.Username(username);
                        h.Password(password);
                    });
                }

                // Configure receive endpoints for each consumer only if consumers are enabled
                if (enableConsumers)
                {
                    cfg.ReceiveEndpoint("bulk-invite-requested", e =>
                    {
                        e.ConfigureConsumer<BulkInviteRequestedEventConsumer>(context);

                        e.UseMessageRetry(r => r.Exponential(
                            retryLimit: 3,
                            minInterval: TimeSpan.FromSeconds(2),
                            maxInterval: TimeSpan.FromSeconds(30),
                            intervalDelta: TimeSpan.FromSeconds(2)));

                        e.PrefetchCount = 10;
                        e.ConcurrentMessageLimit = 5;
                    });

                    cfg.ReceiveEndpoint("invitation-accepted", e =>
                    {
                        e.ConfigureConsumer<InvitationAcceptedEventConsumer>(context);

                        e.UseMessageRetry(r => r.Exponential(
                            retryLimit: 3,
                            minInterval: TimeSpan.FromSeconds(1),
                            maxInterval: TimeSpan.FromSeconds(10),
                            intervalDelta: TimeSpan.FromSeconds(1)));

                        e.PrefetchCount = 20;
                        e.ConcurrentMessageLimit = 10;
                    });

                    cfg.ReceiveEndpoint("bulk-import-job-completed", e =>
                    {
                        e.ConfigureConsumer<BulkImportJobCompletedEventConsumer>(context);

                        e.UseMessageRetry(r => r.Exponential(
                            retryLimit: 3,
                            minInterval: TimeSpan.FromSeconds(1),
                            maxInterval: TimeSpan.FromSeconds(10),
                            intervalDelta: TimeSpan.FromSeconds(1)));

                        e.PrefetchCount = 10;
                        e.ConcurrentMessageLimit = 5;
                    });

                    cfg.ReceiveEndpoint("license-assignment-activated", e =>
                    {
                        e.ConfigureConsumer<LicenseAssignmentActivatedEventConsumer>(context);

                        e.UseMessageRetry(r => r.Exponential(
                            retryLimit: 3,
                            minInterval: TimeSpan.FromSeconds(1),
                            maxInterval: TimeSpan.FromSeconds(10),
                            intervalDelta: TimeSpan.FromSeconds(1)));

                        e.PrefetchCount = 20;
                        e.ConcurrentMessageLimit = 10;
                    });

                    cfg.ReceiveEndpoint("license-assignment-revoked", e =>
                    {
                        e.ConfigureConsumer<LicenseAssignmentRevokedEventConsumer>(context);

                        e.UseMessageRetry(r => r.Exponential(
                            retryLimit: 3,
                            minInterval: TimeSpan.FromSeconds(1),
                            maxInterval: TimeSpan.FromSeconds(10),
                            intervalDelta: TimeSpan.FromSeconds(1)));

                        e.PrefetchCount = 20;
                        e.ConcurrentMessageLimit = 10;
                    });

                    cfg.ReceiveEndpoint("license-assignment-created", e =>
                    {
                        e.ConfigureConsumer<LicenseAssignmentCreatedEventConsumer>(context);

                        e.UseMessageRetry(r => r.Exponential(
                            retryLimit: 3,
                            minInterval: TimeSpan.FromSeconds(1),
                            maxInterval: TimeSpan.FromSeconds(10),
                            intervalDelta: TimeSpan.FromSeconds(1)));

                        e.PrefetchCount = 20;
                        e.ConcurrentMessageLimit = 10;
                    });

                    cfg.ReceiveEndpoint("license-assignment-deleted", e =>
                    {
                        e.ConfigureConsumer<LicenseAssignmentDeletedEventConsumer>(context);

                        e.UseMessageRetry(r => r.Exponential(
                            retryLimit: 3,
                            minInterval: TimeSpan.FromSeconds(1),
                            maxInterval: TimeSpan.FromSeconds(10),
                            intervalDelta: TimeSpan.FromSeconds(1)));

                        e.PrefetchCount = 20;
                        e.ConcurrentMessageLimit = 10;
                    });
                }

                // Global retry
                cfg.UseMessageRetry(r => r.Intervals(
                    TimeSpan.FromSeconds(1),
                    TimeSpan.FromSeconds(5),
                    TimeSpan.FromSeconds(10)));
            });
        });
    }

    private static void AddGrpcClients(IServiceCollection services, IConfiguration configuration)
    {
        var orderServiceAddress = configuration["GrpcServices:OrderService:Address"]
            ?? "https://localhost:7006";

        services.AddGrpcClient<GrpcLicenseAssignmentService.GrpcLicenseAssignmentServiceClient>(options =>
        {
            options.Address = new Uri(orderServiceAddress);
        });

        services.AddGrpcClient<GrpcOrganizationService.GrpcOrganizationServiceClient>(options =>
        {
            options.Address = new Uri(orderServiceAddress);
        });

        services.AddScoped<IOrderLicenseService,
           OrderLicenseService>();
    }

    private static void EnsureDbContextRegistered(
        IServiceCollection services,
        IConfiguration configuration
    )
    {
        var dbContextDescriptor = services.FirstOrDefault(x =>
            x.ServiceType == typeof(ApplicationDbContext)
        );
        var dbContextOptionsDescriptor = services.FirstOrDefault(x =>
            x.ServiceType == typeof(DbContextOptions<ApplicationDbContext>)
        );

        if (dbContextDescriptor == null && dbContextOptionsDescriptor == null)
        {
            var connectionString =
                configuration.GetConnectionString("stemifyidentity")
    ?? configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "No database connection string found. Please configure 'DefaultConnection' or 'stemifyidentity' connectionstring."
                );

            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseNpgsql(
                    connectionString,
                    npgsqlOptions =>
                    {
                        npgsqlOptions.MigrationsAssembly("Identity.Infrastructure");
                        npgsqlOptions.EnableRetryOnFailure(
                            maxRetryCount: 5,
                            maxRetryDelay: TimeSpan.FromSeconds(10),
                            errorCodesToAdd: null
                        );
                    }
                );

                options.UseOpenIddict<Guid>();

                if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development")
                {
                    options.EnableSensitiveDataLogging();
                    options.EnableDetailedErrors();
                }
            });
        }
    }
}
