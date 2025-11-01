using Contracts.Abstractions.Services;
using Identity.Application.Common.Interfaces.Repositories;
using Identity.Domain.Entities;
using Identity.Domain.Enums;
using Identity.Domain.Events;
using MassTransit;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using Identity.Application.Common.Interfaces.Grpc;

namespace Identity.Infrastructure.BackgroundServices.Consumers;

/// <summary>
/// Consumer that processes bulk invitation requests asynchronously
/// Reads CSV data from BulkImportJob and creates individual invitations
/// </summary>
public class BulkInviteRequestedEventConsumer : IConsumer<BulkInviteRequestedEvent>
{
    private readonly IBulkImportJobRepository _jobRepository;
    private readonly IInvitationRepository _invitationRepository;
    private readonly IEmailService _emailService;
    private readonly ILogger<BulkInviteRequestedEventConsumer> _logger;
    private const int BatchSize = 50;
    private const int MaxRetries = 3;
    private readonly IOrderLicenseService _orderLicenseService;

    public BulkInviteRequestedEventConsumer(
        IBulkImportJobRepository jobRepository,
        IInvitationRepository invitationRepository,
        IEmailService emailService,
        IOrderLicenseService orderLicenseService,
        ILogger<BulkInviteRequestedEventConsumer> logger)
    {
        _jobRepository = jobRepository;
        _invitationRepository = invitationRepository;
        _emailService = emailService;
        _orderLicenseService = orderLicenseService;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<BulkInviteRequestedEvent> context)
    {
        var @event = context.Message;

        _logger.LogInformation(
            "🎯 ===== BulkInviteRequestedEventConsumer STARTED ===== Job {JobId} with {TotalCount} invitations",
            @event.BulkImportJobId,
            @event.TotalCount);

        try
        {
            // 1. Get job from database
            var job = await _jobRepository.FindByIdAsync(@event.BulkImportJobId);
            if (job == null)
            {
                _logger.LogError("Job {JobId} not found", @event.BulkImportJobId);
                return;
            }

            // 2. Mark job as started
            job.Start();
            await _jobRepository.UpdateAsync(job);

            // 3. Deserialize CSV data
            var csvRows = JsonSerializer.Deserialize<List<CsvInvitationRowData>>(job.CsvDataJson);
            if (csvRows == null || !csvRows.Any())
            {
                _logger.LogError("No CSV data found in job {JobId}", job.Id);
                job.MarkAsFailed("No CSV data to process");
                await _jobRepository.UpdateAsync(job);
                return;
            }

            _logger.LogInformation(
                "Job {JobId}: Processing {Count} invitations in batches of {BatchSize}",
                job.Id,
                csvRows.Count,
                BatchSize);

            // 4. Process invitations in batches
            var batches = csvRows.Chunk(BatchSize);

            foreach (var batch in batches)
            {
                await ProcessBatchAsync(job, batch.ToList(), @event.OrganizationId, @event.RequestedBy);
            }

            // 5. Job will be marked as completed automatically via CheckCompletion() in RecordSuccess/RecordFailure
            // No need to call Complete() - it happens when ProcessedCount >= TotalCount

            _logger.LogInformation(
                "Job {JobId} completed: {SuccessCount} succeeded, {FailedCount} failed",
                job.Id,
                job.SuccessCount,
                job.FailedCount);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing BulkInviteRequestedEvent for job {JobId}", @event.BulkImportJobId);

            // Mark job as failed
            var job = await _jobRepository.FindByIdAsync(@event.BulkImportJobId);
            if (job != null)
            {
                job.MarkAsFailed(ex.Message);
                await _jobRepository.UpdateAsync(job);
            }
        }
    }

    private async Task ProcessBatchAsync(
        BulkImportJob job,
        List<CsvInvitationRowData> batch,
        int organizationId,
        Guid requestedBy)
    {
        foreach (var row in batch)
        {
            var retryCount = 0;
            var success = false;

            while (retryCount < MaxRetries && !success)
            {
                try
                {
                    // Create invitation
                    var invitation = Invitation.Create(
                        organizationId: organizationId,
                        email: row.Email,
                        targetRole: row.Role,
                        licenseType: row.LicenseType,
                        invitedBy: requestedBy,
                        processedByJobId: job.Id,
                        fullName: row.FullName,
                        firstName: row.FirstName,
                        lastName: row.LastName,
                        classId: row.ClassId,
                        externalId: row.ExternalId,
                        subscriptionOrderId: null,
                        expirationDays: 30
                    );

                    // Save invitation
                    await _invitationRepository.AddAsync(invitation);

                    // Send email
                    await SendInvitationEmailAsync(invitation, organizationId);

                    // Mark invitation as sent
                    invitation.MarkAsSent();
                    await _invitationRepository.UpdateAsync(invitation);

                    // Record success
                    job.RecordSuccess();
                    success = true;

                    _logger.LogDebug(
                        "Successfully created invitation for {Email} (Job: {JobId})",
                        row.Email,
                        job.Id);
                }
                catch (Exception ex)
                {
                    retryCount++;

                    if (retryCount >= MaxRetries)
                    {
                        // Record failure after max retries
                        job.RecordFailure(row.Email, ex.Message);

                        _logger.LogWarning(ex,
                            "Failed to create invitation for {Email} after {Retries} attempts (Job: {JobId})",
                            row.Email,
                            MaxRetries,
                            job.Id);
                    }
                    else
                    {
                        // Wait before retry with exponential backoff
                        var delay = TimeSpan.FromSeconds(Math.Pow(2, retryCount));
                        await Task.Delay(delay);

                        _logger.LogWarning(
                            "Retrying invitation for {Email} (Attempt {Attempt}/{MaxRetries})",
                            row.Email,
                            retryCount,
                            MaxRetries);
                    }
                }
            }
        }

        // Save progress after each batch
        await _jobRepository.UpdateAsync(job);

        _logger.LogInformation(
            "Job {JobId}: Batch completed. Progress: {Processed}/{Total} ({Percentage}%)",
            job.Id,
            job.ProcessedCount,
            job.TotalCount,
            job.ProgressPercentage);
    }

    private async Task SendInvitationEmailAsync(Invitation invitation, int organizationId)
    {
         var organization = await _orderLicenseService.GetOrganizationAsync(organizationId);
        var organizationName = string.IsNullOrWhiteSpace(organization.Name)
            ? $"Organization {organizationId}"
            : organization.Name;
        var inviteUrl = $"https://app.stemify.com/invite/accept?token={invitation.Token.Value}";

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
    }
}

/// <summary>
/// Data class for deserializing CSV rows from JSON
/// </summary>
public class CsvInvitationRowData
{
    public string Email { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public string LicenseType { get; set; } = string.Empty;
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? FullName { get; set; }
    public string? ClassId { get; set; }
    public string? ExternalId { get; set; }
}
