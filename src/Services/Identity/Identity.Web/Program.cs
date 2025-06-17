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

        // Add application services (includes MediatR configuration)
        builder.Services.AddApplicationServices().AddInfrastructureServices(builder.Configuration);

        // Web layer services
        builder.Services.AddHybridCache();
        builder.Services.TryAddSingleton<RevokeAccessTokenMiddleware>();
        builder.Services.AddHttpContextAccessor();

        // Add controllers with views (MVC pattern for OAuth2 flow)
        builder.Services.AddControllersWithViews();

        var app = builder.Build();

        // Map default endpoints
        app.MapDefaultEndpoints();

        // Jason Taylor approach - Middleware pipeline
        await EnsureDatabaseInitialized(app);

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

        // Create a scope and call the service manually - Following Classroom service pattern
        using var scope = app.Services.CreateScope();
        var services = scope.ServiceProvider;
        var context = services.GetRequiredService<ApplicationDbContext>();
        var seeder = services.GetRequiredService<ApplicationDbContextSeed>();
        var logger = services.GetRequiredService<ILogger<Program>>();

        try
        {
            // Seed the database with data
            await seeder.SeedAsync();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred during seeding");
        }

        app.Run();
    }

    private static async Task EnsureDatabaseInitialized(WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

        try
        {
            // Force apply migrations in development - essential for Aspire environment
            if (app.Environment.IsDevelopment())
            {
                logger.LogInformation("=== INITIALIZING DATABASE ===");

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

                // Wait a bit for PostgreSQL to be fully ready
                await Task.Delay(3000);

                // Use production-safe migration approach with retry logic
                int retryCount = 0;
                bool success = false;
                while (retryCount < 15 && !success)
                {
                    try
                    {
                        retryCount++;
                        logger.LogInformation(
                            "Database initialization attempt {RetryCount}/15...",
                            retryCount
                        );

                        // Use the production-safe migration method
                        await context.SafelyApplyMigrationsAsync(logger);
                        logger.LogInformation("✅ Database migrations applied successfully!");
                        success = true;
                    }
                    catch (Exception ex)
                    {
                        logger.LogWarning(
                            ex,
                            "Database initialization attempt {RetryCount} failed: {Message}",
                            retryCount,
                            ex.Message
                        );

                        // Check if this is a known constraint issue and provide specific guidance
                        if (
                            ex.Message.Contains("FK_StudentProfiles_Users_Id")
                            || ex.Message.Contains("FK_TeacherProfiles_Users_Id")
                        )
                        {
                            logger.LogWarning(
                                "🔧 Constraint conflict detected. This will be handled automatically on retry."
                            );
                        }
                        else if (ex.Message.Contains("does not exist"))
                        {
                            logger.LogWarning(
                                "Database does not exist, will be created on next attempt"
                            );
                        }

                        if (retryCount < 15)
                        {
                            logger.LogInformation("Retrying in 3 seconds...");
                            await Task.Delay(3000);
                        }
                    }
                }

                if (!success)
                {
                    logger.LogError(
                        "❌ Cannot initialize database after 15 attempts. Application will continue but may not work properly."
                    );
                }
            }
        }
        catch (Exception ex)
        {
            logger.LogError(
                ex,
                "An error occurred while migrating the database: {ErrorMessage}",
                ex.Message
            );

            // In development, don't throw to allow app to start without database
            if (app.Environment.IsDevelopment())
            {
                logger.LogWarning(
                    "Continuing app startup without database migrations due to error."
                );
            }
            else
            {
                throw;
            }
        }
    }
}
