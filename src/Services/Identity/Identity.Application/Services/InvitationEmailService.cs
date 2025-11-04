using Common.Logging.Metrics;
using Contracts.Abstractions.Services;
using Identity.Application.Common.Interfaces.Grpc;
using Identity.Application.Common.Interfaces.Services;
using Identity.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Identity.Application.Services;

public class InvitationEmailService : IInvitationEmailService
{
    private readonly Contracts.Abstractions.Services.IEmailService _emailService;
    private readonly IOrderLicenseService _orderLicenseService;
    private readonly IConfiguration _configuration;
    private readonly ILogger<InvitationEmailService> _logger;

    public InvitationEmailService(
        Contracts.Abstractions.Services.IEmailService emailService,
        IOrderLicenseService orderLicenseService,
        IConfiguration configuration,
        ILogger<InvitationEmailService> logger)
    {
        _emailService = emailService ?? throw new ArgumentNullException(nameof(emailService));
        _orderLicenseService = orderLicenseService ?? throw new ArgumentNullException(nameof(orderLicenseService));
        _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task SendInvitationEmailAsync(
        Invitation invitation,
        int organizationId,
        CancellationToken cancellationToken = default)
    {
        if (invitation == null)
            throw new ArgumentNullException(nameof(invitation));

        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        try
        {
            // Get organization info
            var organization = await _orderLicenseService.GetOrganizationAsync(
                organizationId,
                cancellationToken);

            var organizationName = string.IsNullOrWhiteSpace(organization.Name)
                ? $"Organization {organizationId}"
                : organization.Name;

            // Read Backend URL from configuration (for OAuth flow)
            var backendUrl = _configuration["BackendUrl"]
                ?? throw new InvalidOperationException("BackendUrl is not configured in appsettings.json");
            var inviteUrl = $"{backendUrl.TrimEnd('/')}/api/invitations/accept-oauth?token={invitation.Token.Value}";

            // Build email body
            var emailBody = $@"
                <h2>You've been invited to join {organizationName}!</h2>
                <p>Hello {invitation.FirstName ?? "there"},</p>
                <p>You have been invited to join {organizationName} as a {invitation.TargetRole}.</p>
                <p>Click the link below to accept your invitation:</p>
                <p><a href=""{inviteUrl}"">Accept Invitation</a></p>
                <p>This invitation will expire on {invitation.ExpiresAt:MMM dd, yyyy}.</p>
                <p>If you have any questions, please contact your organization administrator.</p>
            ";

            
            await _emailService.SendEmailAsync(
                to: invitation.InviteeEmail.Value,
                subject: $"Invitation to join {organizationName}",
                body: emailBody,
                isHtml: true);

            stopwatch.Stop();
            IdentityMetrics.RecordEmailVerification("sent");

            _logger.LogDebug(
                "Invitation email sent successfully to {Email} for invitation {InvitationId}",
                invitation.InviteeEmail.Value,
                invitation.Id);
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            IdentityMetrics.RecordEmailVerification("failed");

            _logger.LogError(ex,
                "Failed to send invitation email to {Email} for invitation {InvitationId}",
                invitation.InviteeEmail.Value,
                invitation.Id);
            throw; 
        }
    }
}

