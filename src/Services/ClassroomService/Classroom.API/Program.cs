using Classroom.API.Extensions;
using Classroom.API.Services;
using Classroom.Application.Extensions;
using Classroom.Infrastructure.Extensions;
using Classroom.Infrastructure.Persistence;
using Infrastructure.Middlewares;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// 🔧 CRITICAL FIX: Configure Kestrel for dynamic port allocation
// Let Azure Container Apps handle port assignment to avoid conflicts
builder.WebHost.ConfigureKestrel(options =>
{
    Console.WriteLine($"🔧 Classroom API - Environment: {builder.Environment.EnvironmentName}");

    // Use dynamic port allocation - let Azure Container Apps assign the port
    // This prevents port binding conflicts in production
    if (builder.Environment.IsProduction())
    {
        // In production, Azure Container Apps will set the PORT environment variable
        var port = Environment.GetEnvironmentVariable("PORT");
        if (!string.IsNullOrEmpty(port) && int.TryParse(port, out var portNumber))
        {
            Console.WriteLine($"🔧 Classroom API - Using Azure Container Apps assigned port: {portNumber}");
            options.ListenAnyIP(portNumber, listenOptions =>
            {
                listenOptions.Protocols = Microsoft.AspNetCore.Server.Kestrel.Core.HttpProtocols.Http1AndHttp2;
                Console.WriteLine($"✅ Classroom API - Configured endpoint on port {portNumber} with HTTP/1.1 and HTTP/2 support");
            });
        }
        else
        {
            // Fallback to default behavior if PORT is not set
            Console.WriteLine("🔧 Classroom API - No PORT environment variable found, using default configuration");
        }

        // Production-specific settings for Azure Container Apps
        options.Limits.MaxConcurrentConnections = 1000;
        options.Limits.MaxConcurrentUpgradedConnections = 100;
        options.Limits.MaxRequestBodySize = 30_000_000; // 30MB
        options.Limits.RequestHeadersTimeout = TimeSpan.FromSeconds(30);

        Console.WriteLine("🔧 Classroom API - Production limits configured");
    }
    else
    {
        // Development mode - use port 8080 for consistency
        var port = 8080;
        Console.WriteLine($"🔧 Classroom API - Development mode using port: {port}");
        options.ListenAnyIP(port, listenOptions =>
        {
            listenOptions.Protocols = Microsoft.AspNetCore.Server.Kestrel.Core.HttpProtocols.Http1AndHttp2;
            listenOptions.UseConnectionLogging();
            Console.WriteLine($"✅ Classroom API - Development endpoint configured on port {port}");
        });
    }
});

// Add security middleware for internal gRPC calls
// builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
//     .AddJwtBearer(options =>
//     {
//         options.Authority = builder.Configuration["IdentityServiceUrl"];
//         options.RequireHttpsMetadata = false; // Allow HTTP for internal calls
//         options.TokenValidationParameters.ValidateAudience = false;
//         options.TokenValidationParameters.NameClaimType = "username";
//     });

// // Add authorization for gRPC services
// builder.Services.AddAuthorization(options =>
// {
//     options.AddPolicy("InternalService", policy =>
//         policy.RequireClaim("scope", "internal_api"));
// });

// Add services to the container.

builder.Services.AddControllers();

builder.AddNpgsqlDbContext<ClassroomDbContext>(
    "stemifyclassroom",
    configureSettings: settings =>
    {
        settings.CommandTimeout = 30;
    },
    configureDbContextOptions: options =>
    {
        options.UseNpgsql(npgsqlOptions =>
        {
            npgsqlOptions.EnableRetryOnFailure(
                maxRetryCount: 5,
                maxRetryDelay: TimeSpan.FromSeconds(10),
                errorCodesToAdd: null
            );
        });
        if (builder.Environment.IsDevelopment())
        {
            options.EnableSensitiveDataLogging();
            options.EnableDetailedErrors();
        }
    }
);

builder
    .Services.AddInfrastructureServices(builder.Configuration)
    .AddApplicationServices(builder.Configuration)
    .AddApiServices(builder.Configuration);

// Add database health checks for Container Apps health probes
builder.Services.AddHealthChecks()
    .AddCheck("classroom-api-startup", () => HealthCheckResult.Healthy("Classroom API is running"));

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.MapDefaultEndpoints();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ErrorWrappingMiddleware>();

// 🔍 Azure Container Apps gRPC debugging middleware
app.Use(
    async (context, next) =>
    {
        var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();

        // Log all incoming requests for debugging
        logger.LogInformation(
            "🌐 Classroom API - Incoming request: {Method} {Path} | Protocol: {Protocol} | Host: {Host} | RemoteIP: {RemoteIP}",
            context.Request.Method,
            context.Request.Path,
            context.Request.Protocol,
            context.Request.Host,
            context.Connection.RemoteIpAddress
        );

        // Special logging for gRPC requests
        if (
            context.Request.Path.StartsWithSegments("/classroom.")
            || context.Request.ContentType?.Contains("application/grpc") == true
        )
        {
            logger.LogInformation(
                "🔧 gRPC Request - Path: {Path} | Content-Type: {ContentType} | User-Agent: {UserAgent}",
                context.Request.Path,
                context.Request.ContentType,
                context.Request.Headers.UserAgent.ToString()
            );
        }

        await next();

        // Log response for debugging
        logger.LogInformation(
            "📤 Response - Status: {StatusCode} | Content-Type: {ContentType}",
            context.Response.StatusCode,
            context.Response.ContentType
        );
    }
);

// Add security middleware for internal request validation
// app.Use(async (context, next) =>
// {
//     var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();

//     // Check if this is a gRPC request
//     var isGrpcRequest = context.Request.Path.StartsWithSegments("/classroom.");

//     if (isGrpcRequest)
//     {
//         // Log security events for gRPC calls
//         logger.LogInformation(
//             "🔒 gRPC Security Check - Path: {Path}, Protocol: {Protocol}, RemoteIP: {RemoteIP}",
//             context.Request.Path,
//             context.Request.Protocol,
//             context.Connection.RemoteIpAddress
//         );

//         // Validate internal request (optional - for additional security)
//         var userAgent = context.Request.Headers.UserAgent.ToString();
//         var isInternalRequest = userAgent.Contains("ApiGateway") ||
//                                context.Request.Headers.ContainsKey("X-Internal-Request");

//         if (!isInternalRequest)
//         {
//             logger.LogWarning(
//                 "⚠️ Potential external gRPC access attempt - UserAgent: {UserAgent}",
//                 userAgent
//             );
//         }
//     }

//     await next();
// });

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapGrpcService<ClassroomGrpcService>();
app.MapGrpcService<EnrollmentGrpcService>();
app.MapGrpcService<ClassroomResourceGrpcService>();
app.MapGrpcService<StudentProgressGrpcService>();

app.MapControllers();

// Safe database initialization with retry logic (similar to Identity service approach)
_ = Task.Run(async () =>
{
    using var scope = app.Services.CreateScope();
    var services = scope.ServiceProvider;
    var classroomDbContext = services.GetRequiredService<ClassroomDbContext>();
    var classroomDbSeed = scope.ServiceProvider.GetRequiredService<ClassroomDbContextSeed>();
    var logger = services.GetRequiredService<ILogger<Program>>();

    const int maxRetries = 10;
    const int retryDelayMs = 5000;

    for (int retryCount = 1; retryCount <= maxRetries; retryCount++)
    {
        try
        {
            logger.LogInformation(
                "🔄 Classroom API - Database initialization attempt {RetryCount}/{MaxRetries}...",
                retryCount,
                maxRetries
            );

            // Wait a bit for PostgreSQL to be ready
            if (retryCount == 1)
            {
                await Task.Delay(10000); // Initial wait
            }

            // Test connection and create database if not exists
            await EnsureDatabaseExists(classroomDbContext, logger);

            // Test connection first
            await classroomDbContext.Database.OpenConnectionAsync();
            await classroomDbContext.Database.CloseConnectionAsync();

            // Migrate changes to the database
            await classroomDbContext.Database.MigrateAsync();
            logger.LogInformation("✅ Classroom API - Database migrations completed");

            // Seed the database with data
            await classroomDbSeed.SeedAsync();
            logger.LogInformation("✅ Classroom API - Database seeding completed");

            logger.LogInformation("🎉 Classroom API - Database initialization successful!");
            return;
        }
        catch (Exception ex)
        {
            logger.LogWarning(
                ex,
                "⚠️ Classroom API - Database initialization attempt {RetryCount} failed: {Message}",
                retryCount,
                ex.Message
            );

            if (retryCount < maxRetries)
            {
                logger.LogInformation(
                    "⏳ Classroom API - Retrying in {Delay} seconds...",
                    retryDelayMs / 1000
                );
                await Task.Delay(retryDelayMs);
            }
            else
            {
                logger.LogError(
                    ex,
                    "🔥 Classroom API - Database initialization failed after {MaxRetries} attempts. Service will start but data may not be available.",
                    maxRetries
                );
            }
        }
    }
});

static async Task EnsureDatabaseExists(ClassroomDbContext context, ILogger logger)
{
    try
    {
        logger.LogInformation("🔌 Testing PostgreSQL server and Classroom database...");

        // Get connection string and parse it
        var connectionString = context.Database.GetConnectionString();
        logger.LogInformation(
            "[DEBUG] Classroom API - Connection String: {ConnectionString}",
            connectionString
        );

        // Parse connection string to get database name
        var connectionBuilder = new NpgsqlConnectionStringBuilder(connectionString);
        var databaseName = connectionBuilder.Database;
        var serverConnectionString = connectionBuilder.ConnectionString.Replace(
            $"Database={databaseName}",
            "Database=postgres"
        );

        logger.LogInformation("🏗️ Checking if database '{DatabaseName}' exists...", databaseName);

        // Connect to postgres database to check if target database exists
        using (var serverConnection = new NpgsqlConnection(serverConnectionString))
        {
            await serverConnection.OpenAsync();
            logger.LogInformation("✅ Connected to PostgreSQL server");

            // Check if database exists
            using (
                var cmd = new NpgsqlCommand(
                    $"SELECT 1 FROM pg_database WHERE datname = '{databaseName}'",
                    serverConnection
                )
            )
            {
                var exists = await cmd.ExecuteScalarAsync();

                if (exists == null)
                {
                    logger.LogInformation(
                        "🔨 Database '{DatabaseName}' does not exist. Creating it...",
                        databaseName
                    );

                    // Create database
                    using (
                        var createCmd = new NpgsqlCommand(
                            $"CREATE DATABASE \"{databaseName}\"",
                            serverConnection
                        )
                    )
                    {
                        await createCmd.ExecuteNonQueryAsync();
                        logger.LogInformation(
                            "✅ Database '{DatabaseName}' created successfully",
                            databaseName
                        );
                    }
                }
                else
                {
                    logger.LogInformation(
                        "✅ Database '{DatabaseName}' already exists",
                        databaseName
                    );
                }
            }
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "❌ Failed to ensure database exists: {Message}", ex.Message);
        throw;
    }
}

app.Run();
