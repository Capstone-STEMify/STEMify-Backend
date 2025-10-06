using Microsoft.EntityFrameworkCore;
using Saga.Orchestrator.Domain;

namespace Saga.Orchestrator.Infrastructure;

public class SagaDbContext : DbContext
{
    public SagaDbContext(DbContextOptions<SagaDbContext> options) : base(options) { }

    public DbSet<CheckoutSaga> CheckoutSagas => Set<CheckoutSaga>();
    public DbSet<ProcessedWebhookEvent> ProcessedWebhookEvents => Set<ProcessedWebhookEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var saga = modelBuilder.Entity<CheckoutSaga>();
        saga.HasKey(x => x.Id);
        saga.Property(x => x.Status).HasConversion<int>();
        saga.Property(x => x.RowVersion).IsRowVersion();
        saga.Property(x => x.UserId).IsRequired();
        saga.Property(x => x.CartId).IsRequired();
        saga.Property(x => x.Currency).HasMaxLength(10).IsRequired();
        saga.HasIndex(x => x.SagaKey).HasDatabaseName("IX_CheckoutSaga_SagaKey");
        saga.HasIndex(x => x.OrderId).HasDatabaseName("IX_CheckoutSaga_OrderId");
        saga.HasIndex(x => x.PaymentIntentId).HasDatabaseName("IX_CheckoutSaga_PaymentIntentId");

        var webhook = modelBuilder.Entity<ProcessedWebhookEvent>();
        webhook.HasKey(x => x.Id);
        webhook.HasIndex(x => new { x.Provider, x.EventId }).IsUnique();
    }
}


