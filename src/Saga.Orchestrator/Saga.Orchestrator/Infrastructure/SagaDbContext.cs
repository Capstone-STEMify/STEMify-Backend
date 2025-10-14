using Microsoft.EntityFrameworkCore;
using Saga.Orchestrator.Domain;

namespace Saga.Orchestrator.Infrastructure;

public class SagaDbContext : DbContext
{
    public SagaDbContext(DbContextOptions<SagaDbContext> options) : base(options) { }

    public DbSet<CheckoutSaga> CheckoutSagas => Set<CheckoutSaga>();
    public DbSet<ProcessedWebhookEvent> ProcessedWebhookEvents => Set<ProcessedWebhookEvent>();
    public DbSet<SagaOutboxMessage> OutboxMessages => Set<SagaOutboxMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var saga = modelBuilder.Entity<CheckoutSaga>();
        saga.HasKey(x => x.Id);
        saga.Property(x => x.Status).HasConversion<int>();
        saga.Property(x => x.RowVersion).IsRowVersion();
        saga.Property(x => x.UserId).IsRequired().HasMaxLength(100);
        saga.Property(x => x.CartId).IsRequired().HasMaxLength(100);
        saga.Property(x => x.SagaKey).IsRequired().HasMaxLength(200);
        saga.Property(x => x.Currency).HasMaxLength(10).IsRequired();
        saga.Property(x => x.TotalAmount).HasPrecision(18, 2);

        saga.HasIndex(x => x.SagaKey).IsUnique().HasDatabaseName("IX_CheckoutSaga_SagaKey");
        saga.HasIndex(x => x.OrderId).HasDatabaseName("IX_CheckoutSaga_OrderId");
        saga.HasIndex(x => x.QuoteId).HasDatabaseName("IX_CheckoutSaga_QuoteId");
        saga.HasIndex(x => x.PaymentIntentId).HasDatabaseName("IX_CheckoutSaga_PaymentIntentId");
        saga.HasIndex(x => new { x.Status, x.QuoteExpiresAt }).HasDatabaseName("IX_CheckoutSaga_Status_QuoteExpiry");
        saga.HasIndex(x => new { x.Status, x.ReservationExpiresAt }).HasDatabaseName("IX_CheckoutSaga_Status_ReservationExpiry");
        saga.HasIndex(x => new { x.Status, x.PaymentTimeoutAt }).HasDatabaseName("IX_CheckoutSaga_Status_PaymentTimeout");

        var webhook = modelBuilder.Entity<ProcessedWebhookEvent>();
        webhook.HasKey(x => x.Id);
        webhook.HasIndex(x => new { x.Provider, x.EventId }).IsUnique().HasDatabaseName("IX_Webhook_Provider_EventId");

        var outbox = modelBuilder.Entity<SagaOutboxMessage>();
        outbox.HasKey(x => x.Id);
        outbox.Property(x => x.MessageType).IsRequired().HasMaxLength(200);
        outbox.Property(x => x.Payload).IsRequired();
        outbox.HasIndex(x => new { x.Processed, x.CreatedAt }).HasDatabaseName("IX_Outbox_Processed_Created");
    }
}