using Hangfire;
using Hangfire.Dashboard;
using Hangfire.PostgreSql;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Order.Application.Extensions;
using Order.Infrastructure.Extensions;
using Order.Infrastructure.Persistence;
using Hangfire.API.Jobs;

var builder = WebApplication.CreateBuilder(args);

// Add Aspire service defaults (observability, health checks)
builder.AddServiceDefaults();

// Configure additional console logging for development (works alongside OpenTelemetry)
if (builder.Environment.IsDevelopment())
{
    builder.Logging.AddConsole(options =>
    {
        options.FormatterName = "simple";
    });
}

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add Order Service dependencies (Application + Infrastructure layers)
builder.Services.AddApplicationServices(builder.Configuration);
builder.Services.AddInfrastructureServices(builder.Configuration);

// Add Order DbContext for subscription lifecycle workflows (reads from Order database)
builder.AddNpgsqlDbContext<OrderDbContext>(
    "stemifyorder",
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

// Add Hangfire services with PostgreSQL storage (separate database for Hangfire jobs)
var hangfireConnectionString = builder.Configuration.GetConnectionString("stemifyhangfire");
builder.Services.AddHangfire(configuration => configuration
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UsePostgreSqlStorage(c =>
        c.UseNpgsqlConnection(hangfireConnectionString)));

// Add Hangfire server
builder.Services.AddHangfireServer(options =>
{
    options.ServerName = $"Hangfire.API-{Environment.MachineName}";
    options.WorkerCount = Environment.ProcessorCount * 2;
    options.Queues = new[] { "default", "critical", "normal" };
});

// Add MassTransit for event publishing
builder.Services.AddMassTransit(config =>
{
    config.UsingRabbitMq((context, cfg) =>
    {
        cfg.ConfigureEndpoints(context);
    });
});

// Register background jobs
builder.Services.AddScoped<SubscriptionLifecycleJob>();

var app = builder.Build();

// Map Aspire default endpoints (health, metrics)
app.MapDefaultEndpoints();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Configure Hangfire Dashboard with basic authentication
var dashboardUsername = builder.Configuration["HangfireDashboard:Username"] ?? "admin";
var dashboardPassword = builder.Configuration["HangfireDashboard:Password"] ?? "stemify@2025";

app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    Authorization =
    [
        new HangfireCustomBasicAuthenticationFilter
        {
            User = dashboardUsername,
            Pass = dashboardPassword
        }
    ],
    DashboardTitle = "STEMify Background Jobs",
    StatsPollingInterval = 5000
});

// Register recurring jobs on startup
using (var scope = app.Services.CreateScope())
{
    var recurringJobManager = scope.ServiceProvider.GetRequiredService<IRecurringJobManager>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

    try
    {
        recurringJobManager.AddOrUpdate<SubscriptionLifecycleJob>(
            "activate-pending-subscriptions",
            job => job.ActivatePendingSubscriptionsAsync(),
            Cron.Hourly(),
            new RecurringJobOptions
            {
                TimeZone = TimeZoneInfo.Utc
            });

        recurringJobManager.AddOrUpdate<SubscriptionLifecycleJob>(
            "expire-ended-subscriptions",
            job => job.ExpireEndedSubscriptionsAsync(),
            Cron.Hourly(),
            new RecurringJobOptions
            {
                TimeZone = TimeZoneInfo.Utc
            });

        recurringJobManager.AddOrUpdate<SubscriptionLifecycleJob>(
            "check-expiring-subscriptions-30d",
            job => job.CheckExpiringSubscriptions30DaysAsync(),
            Cron.Daily(0,1),
            new RecurringJobOptions
            {
                TimeZone = TimeZoneInfo.Utc
            });

        recurringJobManager.AddOrUpdate<SubscriptionLifecycleJob>(
            "check-expiring-subscriptions-7d",
            job => job.CheckExpiringSubscriptions7DaysAsync(),
            Cron.Daily(0,1),
            new RecurringJobOptions
            {
                TimeZone = TimeZoneInfo.Utc
            });

        recurringJobManager.AddOrUpdate<SubscriptionLifecycleJob>(
            "check-expiring-subscriptions-1d",
            job => job.CheckExpiringSubscriptions1DayAsync(),
            Cron.Daily(0, 1),
            new RecurringJobOptions
            {
                TimeZone = TimeZoneInfo.Utc
            });

        logger.LogInformation("Successfully registered {Count} recurring jobs", 5);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Failed to register recurring jobs");
    }
}

app.Run();

// Basic Authentication Filter for Hangfire Dashboard
public class HangfireCustomBasicAuthenticationFilter : IDashboardAuthorizationFilter
{
    public required string User { get; set; }
    public required string Pass { get; set; }

    public bool Authorize(DashboardContext context)
    {
        var httpContext = context.GetHttpContext();
        var header = httpContext.Request.Headers.Authorization.ToString();

        if (!string.IsNullOrEmpty(header) && header.StartsWith("Basic "))
        {
            var encodedAuth = header["Basic ".Length..].Trim();
            var decodedAuth = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(encodedAuth));
            var credentials = decodedAuth.Split(':');

            if (credentials.Length == 2 && credentials[0] == User && credentials[1] == Pass)
            {
                return true;
            }
        }

        httpContext.Response.Headers.WWWAuthenticate = "Basic realm=\"Hangfire Dashboard\"";
        httpContext.Response.StatusCode = 401;
        return false;
    }
}
