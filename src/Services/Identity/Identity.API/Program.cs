using Common.Logging.Extensions;
using FluentValidation;
using Identity.API.Middleware;
using Identity.API.Services;
using Identity.Application.Extensions;
using Identity.Infrastructure;
using Identity.Infrastructure.Data;
using Infrastructure.Middlewares;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

builder.AddCustomSerilog();

builder.AddServiceDefaults();

if (!builder.Environment.IsDevelopment())
{
    builder.WebHost.ConfigureKestrel(options =>
    {
        var httpPort = builder.Configuration.GetValue<int?>("PORT")
            ?? builder.Configuration.GetValue<int?>("ASPNETCORE_HTTP_PORTS")
            ?? 8083;
        
        var grpcPort = builder.Configuration.GetValue<int?>("GRPC_PORT") ?? 5083;
        
        // Port for HTTP/1.1 + HTTP/2 (REST API, JSON transcoding from gateway)
        options.ListenAnyIP(
            httpPort,
            listenOptions =>
            {
                listenOptions.Protocols = HttpProtocols.Http1AndHttp2;
                listenOptions.UseConnectionLogging();
            }
        );
        
        // Dedicated port for gRPC (HTTP/2 only) - internal service-to-service calls
        options.ListenAnyIP(
            grpcPort,
            listenOptions =>
            {
                listenOptions.Protocols = HttpProtocols.Http2;
                listenOptions.UseConnectionLogging();
            }
        );
        
        options.Limits.MaxConcurrentConnections = 1000;
        options.Limits.MaxConcurrentUpgradedConnections = 100;
        options.Limits.MaxRequestBodySize = 30_000_000; // 30MB
        options.Limits.RequestHeadersTimeout = TimeSpan.FromSeconds(30);
    });
}

builder.Services.AddControllers();

builder.Services.AddValidatorsFromAssemblyContaining<Program>();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddGrpcSwagger();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Identity Service API",
        Version = "v1",
        Description = "gRPC service with HTTP/JSON transcoding"
    });
    c.AddSecurityDefinition(
        "Bearer",
        new Microsoft.OpenApi.Models.OpenApiSecurityScheme
        {
            Description = "JWT Authorization header using the Bearer scheme",
            Name = "Authorization",
            In = Microsoft.OpenApi.Models.ParameterLocation.Header,
            Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
            Scheme = "Bearer",
        }
    );

    c.AddSecurityRequirement(
        new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
        {
            {
                new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                {
                    Reference = new Microsoft.OpenApi.Models.OpenApiReference
                    {
                        Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                        Id = "Bearer",
                    },
                },
                Array.Empty<string>()
            },
        }
    );
});

builder.Services.AddApplicationServices();

builder.Services.AddInfrastructureServices(builder.Configuration);

builder
    .Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = builder.Configuration["OpenIddict:Authority"]; // URL của Identity.Web
        options.Audience = "stemify-api"; // Match với scope trong OpenIddict
        options.RequireHttpsMetadata = false; // Set true trong production

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = false, 
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ClockSkew = TimeSpan.FromMinutes(5),
            NameClaimType = "name",
            RoleClaimType = "role",
        };

        options.Events = new JwtBearerEvents
        {
            OnAuthenticationFailed = context =>
            {
                Console.WriteLine($"Authentication failed: {context.Exception.Message}");
                return Task.CompletedTask;
            },
            OnTokenValidated = context =>
            {
                Console.WriteLine($"Token validated for: {context.Principal?.Identity?.Name}");
                return Task.CompletedTask;
            },
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Teacher", policy => policy.RequireClaim("role", "Teacher"));
    options.AddPolicy("Student", policy => policy.RequireClaim("role", "Student"));
});

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

var dataProtectionKeysPath = Environment.GetEnvironmentVariable("ASPNETCORE_DATA_PROTECTION_KEYS_PATH") 
    ?? "/tmp/keys";
var keysDirectory = new DirectoryInfo(dataProtectionKeysPath);

if (!keysDirectory.Exists)
{
    try
    {
        keysDirectory.Create();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Warning: Could not create Data Protection keys directory at {dataProtectionKeysPath}: {ex.Message}");
    }
}

builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(keysDirectory)
    .SetApplicationName("Stemify.Identity");

builder
    .Services.AddGrpc(options =>
    {
        options.Interceptors.Add<GrpcExceptionInterceptor>();
    })
    .AddJsonTranscoding();

// Apply migrations BEFORE building the app to ensure Outbox tables exist
// before MassTransit Outbox processor starts querying
await ApplyMigrationsBeforeBuildAsync(builder);

var app = builder.Build();

app.Use(async (context, next) =>
{
    var logger = context.RequestServices.GetRequiredService<ILoggerFactory>()
                                      .CreateLogger("RequestLogger");

    logger.LogInformation("➡ Incoming request: {method} {path}, Protocol={protocol}, Scheme={scheme}, Host={host}",
        context.Request.Method,
        context.Request.Path,
        context.Request.Protocol,
        context.Request.Scheme,
        context.Request.Host);

    foreach (var header in context.Request.Headers)
    {
        logger.LogInformation("Header: {key}: {value}", header.Key, header.Value);
    }

    await next();
});


// Map default endpoints (Aspire)
app.MapDefaultEndpoints();

// Configure the HTTP request pipeline.

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "STEMify Identity API v1");
    c.RoutePrefix = "swagger";
});



app.MapGrpcService<UserGrpcService>();
app.MapGrpcService<JobRoleGrpcService>();
app.MapGrpcService<ContactGrpcService>();
app.MapGrpcService<BulkProvisioningGrpcService>();
app.MapGrpcService<InvitationGrpcService>();
app.MapGrpcService<GroupGrpcService>();

app.UseHttpsRedirection();

// Add global exception handling middleware
app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseCors();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

static async Task ApplyMigrationsBeforeBuildAsync(WebApplicationBuilder builder)
{
    var loggerFactory = LoggerFactory.Create(logging => logging.AddConsole());
    var logger = loggerFactory.CreateLogger<Program>();
    
    try
    {
        var connectionString = builder.Configuration.GetConnectionString("stemifyidentity")
            ?? builder.Configuration.GetConnectionString("DefaultConnection");
        
        if (string.IsNullOrEmpty(connectionString))
        {
            logger.LogWarning("No connection string found. Skipping pre-build migrations.");
            return;
        }
        
        var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
        optionsBuilder.UseNpgsql(connectionString, npgsqlOptions =>
        {
            npgsqlOptions.MigrationsAssembly("Identity.Infrastructure");
            npgsqlOptions.EnableRetryOnFailure(
                maxRetryCount: 5,
                maxRetryDelay: TimeSpan.FromSeconds(10),
                errorCodesToAdd: null);
        });
        optionsBuilder.UseOpenIddict<Guid>();
        
        // Create a minimal service provider for the DbContext
        // This is necessary because we need to run migrations before the app is built
        // Suppress the warning as this is a legitimate use case for a temporary service provider
        var services = new ServiceCollection();
        services.AddLogging(logging => logging.AddConsole());
        services.AddSingleton(loggerFactory);
        
#pragma warning disable ASP0000 // Calling 'BuildServiceProvider' from application code results in an additional copy of singleton services being created
        using var serviceProvider = services.BuildServiceProvider();
#pragma warning restore ASP0000
        using var scope = serviceProvider.CreateScope();
        var scopedServiceProvider = scope.ServiceProvider;
        
        using var context = new ApplicationDbContext(optionsBuilder.Options, scopedServiceProvider);
        
        // Check for pending migrations first
        var pendingMigrations = await context.Database.GetPendingMigrationsAsync();
        var appliedMigrations = await context.Database.GetAppliedMigrationsAsync();
        
        if (pendingMigrations.Any())
        {
            
            await context.Database.MigrateAsync();
         }
       
    }
    
    catch (Exception ex)
    {
        logger.LogError(ex, "Failed to apply migrations before app build. This may cause Outbox errors.");
    }
}
