using Contracts.Abstractions.Services;
using Identity.Application.Common.Interfaces.Repositories;
using Identity.Domain.Events;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace Identity.Infrastructure.BackgroundServices.Consumers;

/// <summary>
/// Consumer that handles invitation accepted events
/// Sends welcome emails and notifications
/// </summary>
public class InvitationAcceptedEventConsumer : IConsumer<InvitationAcceptedEvent>
{
    private readonly IEmailService _emailService;
    private readonly IOrganizationUserRepository _organizationUserRepository;
    private readonly ILogger<InvitationAcceptedEventConsumer> _logger;

    public InvitationAcceptedEventConsumer(
        IEmailService emailService,
        IOrganizationUserRepository organizationUserRepository,
        ILogger<InvitationAcceptedEventConsumer> logger)
    {
        _emailService = emailService;
        _organizationUserRepository = organizationUserRepository;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<InvitationAcceptedEvent> context)
    {
        var @event = context.Message;

        _logger.LogInformation(
            "Processing InvitationAcceptedEvent: Invitation {InvitationId} accepted by user {UserId}",
            @event.InvitationId,
            @event.UserId);

        try
        {
            // Send welcome email to new member
            await SendWelcomeEmailAsync(@event);

            _logger.LogInformation(
                "User {UserId} successfully joined organization {OrganizationId} with role {Role}",
                @event.UserId,
                @event.OrganizationId,
                @event.TargetRole);

            // Notify organization admins of new member
            await NotifyOrganizationAdminsAsync(@event);
            // TODO: Update analytics/metrics
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error processing InvitationAcceptedEvent for invitation {InvitationId}",
                @event.InvitationId);

            // Don't throw - we don't want to retry this consumer
            // Acceptance already happened in the command handler
        }
    }

    private async Task NotifyOrganizationAdminsAsync(InvitationAcceptedEvent @event)
    {
        try
        {
            var admins = await _organizationUserRepository.GetOrganizationAdminsAsync(@event.OrganizationId);
            if (admins == null || admins.Count == 0)
            {
                _logger.LogInformation("No organization admins found for organization {OrganizationId}", @event.OrganizationId);
                return;
            }

            var subject = $"New member joined organization {@event.OrganizationId}";
            var body = $@"
                <h2>New Member Joined</h2>
                <p>User <strong>{@event.UserEmail}</strong> has joined your organization.</p>
                <ul>
                    <li><strong>Organization ID:</strong> {@event.OrganizationId}</li>
                    <li><strong>Role:</strong> {@event.TargetRole}</li>
                    <li><strong>Invitation ID:</strong> {@event.InvitationId}</li>
                </ul>
                <p>You can manage members in your admin dashboard.</p>
            ";

            foreach (var admin in admins)
            {
                if (string.IsNullOrWhiteSpace(admin.User?.Email)) continue;
                await _emailService.SendEmailAsync(admin.User.Email, subject, body, isHtml: true);
            }

            _logger.LogInformation(
                "Notified {Count} admins about new member {UserEmail} in organization {OrganizationId}",
                admins.Count, @event.UserEmail, @event.OrganizationId);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex,
                "Failed to notify admins for organization {OrganizationId} about new member {UserEmail}",
                @event.OrganizationId, @event.UserEmail);
        }
    }

    private async Task SendWelcomeEmailAsync(InvitationAcceptedEvent @event)
    {
        try
        {
            var emailBody = $@"
                <h2>Welcome to the Organization!</h2>
                <p>Hi there,</p>
                <p>Your invitation has been successfully accepted. You are now a member with the role: {@event.TargetRole}.</p>
                <p>You can now access your dashboard and start using the platform.</p>
                <p>If you have any questions, please contact your organization administrator.</p>
            ";

            await _emailService.SendEmailAsync(
                to: @event.UserEmail,
                subject: "Welcome! Your invitation has been accepted",
                body: emailBody,
                isHtml: true);

            _logger.LogInformation(
                "Welcome email sent to {Email} for invitation {InvitationId}",
                @event.UserEmail,
                @event.InvitationId);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex,
                "Failed to send welcome email to {Email}",
                @event.UserEmail);
            // Don't throw - email failure shouldn't fail the consumer
        }
    }
}
