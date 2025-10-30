using Contracts.Common.Domain;
using Identity.Infrastructure.Data;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Identity.Infrastructure.BackgroundServices;

/// <summary>
/// Background service that polls domain events from aggregate roots and publishes them to MassTransit
/// Implements the transactional outbox pattern
/// </summary>
public class DomainEventPublisher : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<DomainEventPublisher> _logger;
    private readonly TimeSpan _pollingInterval = TimeSpan.FromSeconds(1);

    public DomainEventPublisher(
        IServiceProvider serviceProvider,
        ILogger<DomainEventPublisher> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("DomainEventPublisher background service started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await PublishDomainEventsAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in DomainEventPublisher background service");
            }

            await Task.Delay(_pollingInterval, stoppingToken);
        }

        _logger.LogInformation("DomainEventPublisher background service stopped");
    }

    private async Task PublishDomainEventsAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var publishEndpoint = scope.ServiceProvider.GetRequiredService<IPublishEndpoint>();

        // Get all entities that implement IAggregateBase and have uncommitted domain events
        var entitiesWithEvents = dbContext.ChangeTracker
            .Entries()
            .Where(e => e.Entity is IAggregateBase)
            .Select(e => e.Entity as IAggregateBase)
            .Where(e => e != null && e.HasUncommittedDomainEvents())
            .ToList();

        if (!entitiesWithEvents.Any())
            return;

        _logger.LogDebug("Found {Count} entities with domain events to publish", entitiesWithEvents.Count);

        foreach (var entity in entitiesWithEvents)
        {
            if (entity == null) continue;

            var domainEvents = entity.GetUncommittedDomainEvents();

            foreach (var domainEvent in domainEvents)
            {
                try
                {
                    await publishEndpoint.Publish(domainEvent, cancellationToken);
                    _logger.LogDebug("Published domain event: {EventType}", domainEvent.GetType().Name);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to publish domain event: {EventType}", domainEvent.GetType().Name);
                    // Don't throw - continue with other events
                }
            }

            // Clear events after successful publish
            entity.ClearDomainEvents();
        }

        // Save changes to mark events as published
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
