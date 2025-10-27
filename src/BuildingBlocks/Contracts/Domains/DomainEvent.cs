using MediatR;
using System.ComponentModel.DataAnnotations;

namespace Contracts.Domains;

public abstract record DomainEvent : INotification
{
    [Key]
    public Guid Id { get; } = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
