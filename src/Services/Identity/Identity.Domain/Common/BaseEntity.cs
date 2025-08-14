using Contracts.Domains;

namespace Identity.Domain.Common;

/// <summary>
/// Base class for all domain entities
/// Provides common properties and domain events functionality
/// </summary>
public abstract class BaseEntity<TKey> : IAggregateRoot<TKey>
{
    private readonly List<DomainEvent> _domainEvents = [];

    protected BaseEntity() { }

    protected BaseEntity(TKey id)
    {
        Id = id;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public TKey Id { get; protected set; } = default!;
    public DateTime CreatedAt { get; protected set; }
    public DateTime UpdatedAt { get; protected set; }

    public IReadOnlyCollection<DomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    protected void AddDomainEvent(DomainEvent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }

    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }
}
