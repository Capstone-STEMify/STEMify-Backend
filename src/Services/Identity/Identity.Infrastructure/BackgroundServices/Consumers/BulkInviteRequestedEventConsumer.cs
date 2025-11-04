using Common.Logging.Metrics;
using Contracts.Abstractions.Services;
using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Interfaces.Repositories;
using Identity.Application.Common.Interfaces.Services;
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
    private readonly IInvitationEmailService _invitationEmailService;
    private readonly ILogger<BulkInviteRequestedEventConsumer> _logger;
    private const int BatchSize = 50;
    private const int MaxRetries = 3;
    private readonly IOrderLicenseService _orderLicenseService;
    private readonly IIdentityUnitOfWork _unitOfWork;

    public BulkInviteRequestedEventConsumer(
        IBulkImportJobRepository jobRepository,
        IInvitationRepository invitationRepository,
        IInvitationEmailService invitationEmailService,
        IOrderLicenseService orderLicenseService,
        IIdentityUnitOfWork unitOfWork,
        ILogger<BulkInviteRequestedEventConsumer> logger)
    {
        _jobRepository = jobRepository;
        _invitationRepository = invitationRepository;
        _invitationEmailService = invitationEmailService;
        _orderLicenseService = orderLicenseService;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<BulkInviteRequestedEvent> context)
    {
        var @event = context.Message;
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();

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
            
            IdentityMetrics.RecordBulkInvitationJob("processing");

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
                await ProcessBatchAsync(job, batch.ToList(), @event.OrganizationId, @event.RequestedBy, context.CancellationToken);
            }

            // 5. Job will be marked as completed automatically via CheckCompletion() in RecordSuccess/RecordFailure

            stopwatch.Stop();
            IdentityMetrics.RecordBulkProvisioningDuration("process", stopwatch.Elapsed);
            
            var jobStatus = job.Status.ToString().ToLower();
            IdentityMetrics.RecordBulkInvitationJob(jobStatus);

            _logger.LogInformation(
                "Job {JobId} completed: {SuccessCount} succeeded, {FailedCount} failed",
                job.Id,
                job.SuccessCount,
                job.FailedCount);
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            IdentityMetrics.RecordBulkProvisioningDuration("process", stopwatch.Elapsed);
            IdentityMetrics.RecordBulkInvitationJob("failed");
            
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
        Guid requestedBy,
        CancellationToken cancellationToken = default)
    {
        var invitations = new List<Invitation>();
        var successCount = 0;
        var failureCount = 0;

        foreach (var row in batch)
        {
            var retryCount = 0;
            var success = false;

            while (retryCount < MaxRetries && !success)
            {
                try
                {
                    var existingInvitation = await _invitationRepository.ExistsForEmailAsync(
                        organizationId,
                        row.Email);

                    if (existingInvitation)
                    {
                        _logger.LogWarning(
                            "Invitation already exists for {Email} (Job: {JobId}). Skipping to prevent duplicate.",
                            row.Email,
                            job.Id);
                        successCount++;
                        success = true;
                        continue;
                    }

                    
                    var invitation = Invitation.Create(
                        organizationId: organizationId,
                        email: row.Email,
                        targetRole: row.Role,
                        licenseType: string.IsNullOrEmpty(row.LicenseType) ? row.Role.ToString() : row.LicenseType,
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

                    // Validate invitation is not null before adding to list
                    if (invitation == null)
                    {
                        throw new InvalidOperationException(
                            $"Failed to create invitation for {row.Email}. Invitation.Create returned null.");
                    }

                    // Add invitation to batch for saving
                    // DO NOT send email here - it will be sent after successful save
                    invitations.Add(invitation);
                    successCount++;
                    success = true;

                    _logger.LogDebug(
                        "Successfully created invitation for {Email} (Job: {JobId}). Will send email after save.",
                        row.Email,
                        job.Id);
                }
                catch (Exception ex)
                {
                    retryCount++;

                    if (retryCount >= MaxRetries)
                    {
                        failureCount++;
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

        // Batch save invitations for better performance
        // This reduces database round-trips significantly
        try
        {
            // Add all invitations to ChangeTracker
            // All invitations are new entities, so we use AddAsync
            foreach (var invitation in invitations)
            {
                if (invitation == null)
                {
                    _logger.LogWarning(
                        "Skipping null invitation in batch save for job {JobId}",
                        job.Id);
                    continue;
                }

                await _invitationRepository.AddAsync(invitation);
            }

            await _unitOfWork.SaveChangesAsync();

             var emailSentCount = 0;
            foreach (var invitation in invitations)
            {
                if (invitation == null) continue;

                try
                {
                    await _invitationEmailService.SendInvitationEmailAsync(
                        invitation,
                        organizationId,
                        cancellationToken);
                    
                    invitation.MarkAsSent(); 
                     emailSentCount++;
                    
                    IdentityMetrics.RecordBulkInvitationProcessed("sent");
                }
                catch (Exception emailEx)
                {
                    IdentityMetrics.RecordBulkInvitationProcessed("failed");
                    
                    _logger.LogWarning(emailEx,
                        "Failed to send email for invitation {Email} (Job: {JobId}). Invitation saved but email not sent.",
                        invitation.InviteeEmail.Value,
                        job.Id);
                    // Continue with other invitations even if one email fails
                }
            }

            // Save email sent status updates (for invitations that were successfully sent)
            // Invitations are already tracked, so MarkAsSent() changes will be persisted
            if (emailSentCount > 0)
            {
                await _unitOfWork.SaveChangesAsync();
            }

            // Record successes AFTER successful save
            // This ensures we only record success when data is actually persisted
            for (int i = 0; i < successCount; i++)
            {
                job.RecordSuccess();
            }

            _logger.LogInformation(
                "Job {JobId}: Batch saved successfully. Saved {Count} invitations ({EmailSentCount} emails sent)",
                job.Id,
                invitations.Count,
                emailSentCount);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Failed to save batch for job {JobId}. {Count} invitations were prepared but not saved. No emails were sent.",
                job.Id,
                invitations.Count);

            // Record failures for all invitations that couldn't be saved
            // Note: Individual row failures are already recorded above with specific email
            // This is for system-level failures during batch save
            for (int i = 0; i < successCount; i++)
            {
                job.RecordFailure("BATCH_SAVE_ERROR", $"Failed to save batch: {ex.Message}");
            }

            throw;
        }
        await _jobRepository.UpdateAsync(job);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation(
            "Job {JobId}: Batch completed. Progress: {Processed}/{Total} ({Percentage}%), Success: {SuccessCount}, Failed: {FailedCount}",
            job.Id,
            job.ProcessedCount,
            job.TotalCount,
            job.ProgressPercentage,
            successCount,
            failureCount);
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
