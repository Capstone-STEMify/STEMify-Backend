using Common.Logging.Extensions;
using Identity.Application.Common.Interfaces;
using Identity.Application.Extensions;
using Identity.Infrastructure;
using Identity.Infrastructure.Data;
using Identity.Infrastructure.Extensions;
using Identity.Infrastructure.Identity;
using Identity.Web.Middlewares;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Identity.Web;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Configure Serilog as early as possible
        builder.AddCustomSerilog();

        // Add service defaults
        builder.AddServiceDefaults();

        // Add Aspire PostgreSQL DbContext
        builder.AddNpgsqlDbContext<ApplicationDbContext>("stemifyidentity",
            configureSettings: settings =>
            {
                settings.CommandTimeout = 30;
            },
            configureDbContextOptions: options =>
            {
                // Configure migrations assembly for the DbContext
                options.UseNpgsql(npgsqlOptions =>
                {
                    npgsqlOptions.MigrationsAssembly("Identity.Infrastructure");
                    npgsqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(10),
                        errorCodesToAdd: null
                    );
                });

                options.UseOpenIddict<Guid>();

                if (builder.Environment.IsDevelopment())
                {
                    options.EnableSensitiveDataLogging();
                    options.EnableDetailedErrors();
                }
            });

        // Add application services (includes MediatR configuration) but without database configuration
        builder.Services.AddApplicationServices().AddInfrastructureServices(builder.Configuration);

        // Web layer services
        builder.Services.AddHybridCache();
        builder.Services.TryAddSingleton<RevokeAccessTokenMiddleware>();
        builder.Services.AddHttpContextAccessor();

        // Add health checks for startup probes with custom database check
        builder.Services.AddHealthChecks()
            .AddDbContextCheck<ApplicationDbContext>("database");

        // Add controllers with views (MVC pattern for OAuth2 flow)
        builder.Services.AddControllersWithViews();

        var app = builder.Build();

        // Map default endpoints
        app.MapDefaultEndpoints();

        // Configure the HTTP request pipeline
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }

        app.UseMiddleware<RevokeAccessTokenMiddleware>();
        app.UseRevokeAccessTokenMiddleware();
        app.UseHttpsRedirection();
        app.UseStaticFiles();
        app.UseRouting();
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");

        app.MapControllers();

        // Add health check endpoints for startup probes
        app.MapHealthChecks("/health");
        app.MapHealthChecks("/health/ready");
        app.MapHealthChecks("/health/live");

        // ⚡ CRITICAL FIX: Initialize database in background after app starts
        // This prevents startup probe failures
        _ = Task.Run(async () =>
        {
            try
            {
                // Wait for app to be fully initialized
                await Task.Delay(2000);
                await EnsureDatabaseInitialized(app);
            }
            catch (Exception ex)
            {
                var logger = app.Services.GetRequiredService<ILogger<Program>>();
                logger.LogError(ex, "🔥 CRITICAL: Background database initialization failed");
            }
        });

        app.Run();
    }

    private static async Task EnsureDatabaseInitialized(WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

        try
        {
            logger.LogInformation("=== 🚀 STARTING BACKGROUND DATABASE INITIALIZATION ===");
            logger.LogInformation("🌍 Environment: {Environment}", app.Environment.EnvironmentName);

            // Check for FORCE_DB_RECREATE environment variable (for migration conflicts)
            var forceRecreate = Environment.GetEnvironmentVariable("FORCE_DB_RECREATE");
            logger.LogInformation(
                "🔍 FORCE_DB_RECREATE environment variable: '{ForceRecreate}'",
                forceRecreate ?? "NULL"
            );

            if (forceRecreate?.ToLower() == "true")
            {
                logger.LogWarning("🔄 FORCE_DB_RECREATE=true detected. Recreating database...");
                try
                {
                    logger.LogInformation("🗑️ Attempting to delete database...");
                    await context.Database.EnsureDeletedAsync();
                    logger.LogInformation("✅ Database deleted successfully.");

                    // Wait a bit for deletion to complete
                    await Task.Delay(2000);
                }
                catch (Exception deleteEx)
                {
                    logger.LogError(
                        deleteEx,
                        "❌ Failed to delete database: {Message}",
                        deleteEx.Message
                    );
                }
            }

            // Wait for PostgreSQL to be fully ready
            await Task.Delay(5000);

            // 🔧 IMPROVED: More robust database creation approach
            int retryCount = 0;
            bool success = false;
            while (retryCount < 10 && !success)
            {
                try
                {
                    retryCount++;
                    logger.LogInformation(
                        "🔄 Database initialization attempt {RetryCount}/10...",
                        retryCount
                    );

                    // First check if we can connect to PostgreSQL server at all
                    logger.LogInformation("🔌 Testing PostgreSQL server connection...");

                    try
                    {
                        await context.Database.OpenConnectionAsync();
                        await context.Database.CloseConnectionAsync();
                        logger.LogInformation("✅ PostgreSQL server is accessible");
                    }
                    catch (Exception connEx)
                    {
                        logger.LogWarning("❌ Cannot connect to PostgreSQL server: {Message}", connEx.Message);
                        throw;
                    }

                    // Now try creating database and applying migrations
                    logger.LogInformation("🏗️ Creating database and applying migrations...");
                    await context.Database.EnsureCreatedAsync();
                    logger.LogInformation("✅ Database structure created");

                    // Apply any pending migrations
                    var pendingMigrations = await context.Database.GetPendingMigrationsAsync();
                    if (pendingMigrations.Any())
                    {
                        logger.LogInformation("📋 Applying {Count} pending migrations...", pendingMigrations.Count());
                        await context.Database.MigrateAsync();
                        logger.LogInformation("✅ Migrations applied successfully");
                    }
                    else
                    {
                        logger.LogInformation("✅ No pending migrations");
                    }

                    success = true;
                    logger.LogInformation("🎉 Database initialization completed successfully!");
                }
                catch (Exception ex)
                {
                    logger.LogWarning(
                        ex,
                        "⚠️ Database initialization attempt {RetryCount} failed: {Message}",
                        retryCount,
                        ex.Message
                    );

                    if (retryCount < 10)
                    {
                        logger.LogInformation("⏳ Retrying in 5 seconds...");
                        await Task.Delay(5000);
                    }
                }
            }

            if (!success)
            {
                logger.LogError(
                    "🔥 CRITICAL: Cannot initialize database after 10 attempts. Application will continue but database features will not work."
                );
                return;
            }

            // === DATABASE SEEDING ===
            // Only proceed with seeding if migrations were successful
            logger.LogInformation("=== 🌱 STARTING DATABASE SEEDING ===");

            // Wait a bit for database to be fully ready
            await Task.Delay(2000);

            // Verify that required tables exist before seeding
            try
            {
                var tablesExist = await VerifyRequiredTablesExist(context, logger);
                if (!tablesExist)
                {
                    logger.LogError("❌ Required tables don't exist. Skipping seeding.");
                    return;
                }

                var seeder = scope.ServiceProvider.GetRequiredService<ApplicationDbContextSeed>();

                // Add retry logic for seeding to handle timing issues
                int seedRetryCount = 0;
                bool seedSuccess = false;
                while (seedRetryCount < 3 && !seedSuccess)
                {
                    try
                    {
                        seedRetryCount++;
                        logger.LogInformation("🌱 Database seeding attempt {RetryCount}/3...", seedRetryCount);

                        // Seed the database with data
                        await seeder.SeedAsync();
                        logger.LogInformation("🎉 Database seeded successfully!");
                        seedSuccess = true;
                    }
                    catch (Exception ex)
                    {
                        logger.LogWarning(ex, "⚠️ Database seeding attempt {RetryCount} failed: {Message}", seedRetryCount, ex.Message);

                        if (seedRetryCount < 3)
                        {
                            logger.LogInformation("⏳ Retrying seeding in 3 seconds...");
                            await Task.Delay(3000);
                        }
                        else
                        {
                            logger.LogError(ex, "🔥 Database seeding failed after 3 attempts. Application will continue but default data may not be available.");
                        }
                    }
                }

                logger.LogInformation("🏁 Database initialization process completed");
            }
            catch (Exception seedEx)
            {
                logger.LogError(seedEx, "❌ Error during seeding process: {Message}", seedEx.Message);
            }
        }
        catch (Exception ex)
        {
            logger.LogError(
                ex,
                "🔥 CRITICAL ERROR in database initialization: {ErrorMessage}",
                ex.Message
            );
        }
    }

    private static async Task<bool> VerifyRequiredTablesExist(ApplicationDbContext context, ILogger logger)
    {
        try
        {
            logger.LogInformation("🔍 Verifying required tables exist...");

            // Try to query AspNetRoles table (this will fail if table doesn't exist)
            try
            {
                var roleCount = await context.Database.ExecuteSqlRawAsync("SELECT COUNT(*) FROM \"AspNetRoles\" LIMIT 1");
                logger.LogInformation("✅ AspNetRoles table exists");
            }
            catch (Exception ex)
            {
                logger.LogWarning("❌ AspNetRoles table verification failed: {Message}", ex.Message);
                return false;
            }

            // Try to query AspNetUsers table
            try
            {
                var userCount = await context.Database.ExecuteSqlRawAsync("SELECT COUNT(*) FROM \"AspNetUsers\" LIMIT 1");
                logger.LogInformation("✅ AspNetUsers table exists");
            }
            catch (Exception ex)
            {
                logger.LogWarning("❌ AspNetUsers table verification failed: {Message}", ex.Message);
                return false;
            }

            logger.LogInformation("✅ All required tables exist - ready for seeding");
            return true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "❌ Failed to verify required tables: {Message}", ex.Message);
            return false;
        }
    }
}
