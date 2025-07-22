using Contracts.Domains;

namespace Identity.Domain.Events;

public record UserLoggedInEvent(
    Guid UserId,
    string Email,
    DateTime LoggedInAt,
    string? IpAddress,
    string? UserAgent
) : DomainEvent;