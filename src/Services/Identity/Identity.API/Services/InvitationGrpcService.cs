using Grpc.Core;
using Identity.Application.Commands.BulkProvisioning.AcceptInvitation;
using Identity.Application.Commands.BulkProvisioning.ResendInvitation;
using Identity.Application.Commands.BulkProvisioning.RevokeInvitation;
using Identity.Application.Queries.BulkProvisioning.ValidateInvitationToken;
using MediatR;
using Shared.Protos.User;

namespace Identity.API.Services;


public class InvitationGrpcService : GrpcInvitation.GrpcInvitationBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<InvitationGrpcService> _logger;

    public InvitationGrpcService(
        IMediator mediator,
        ILogger<InvitationGrpcService> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Accept an invitation via Google SSO
    /// </summary>
    public override async Task<AcceptInvitationResponse> AcceptInvitation(
        AcceptInvitationRequest request,
        ServerCallContext context)
    {
        try
        {
            var command = new AcceptInvitationCommand
            {
                InvitationToken = request.InvitationToken,
                GoogleEmail = request.GoogleEmail,
                GoogleId = request.GoogleId
            };

            var result = await _mediator.Send(command, context.CancellationToken);

            return new AcceptInvitationResponse
            {
                Id = result.Id.ToString(),
                Email = result.Email,
                FirstName = result.FirstName ?? string.Empty,
                LastName = result.LastName ?? string.Empty,
                FullName = result.FullName ?? string.Empty,
                Role = result.Role.ToString(),
                ProfilePictureUrl = result.ProfilePictureUrl ?? string.Empty,
                EmailConfirmed = result.EmailConfirmed,
                CreatedAt = Google.Protobuf.WellKnownTypes.Timestamp.FromDateTime(
                    DateTime.SpecifyKind(result.CreatedAt, DateTimeKind.Utc)),
                OrganizationId = result.OrganizationId ?? 0,
                OrganizationName = result.OrganizationName ?? string.Empty
            };
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Invitation not found: {Token}", request.InvitationToken);
            throw new RpcException(new Status(StatusCode.NotFound, "Invitation not found"));
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Invalid invitation state: {Token}", request.InvitationToken);
            throw new RpcException(new Status(StatusCode.FailedPrecondition, ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error accepting invitation: {Token}", request.InvitationToken);
            throw new RpcException(new Status(StatusCode.Internal,
                "An error occurred while accepting invitation"));
        }
    }

    /// <summary>
    /// Resend an invitation email
    /// </summary>
    public override async Task<ResendInvitationResponse> ResendInvitation(
        ResendInvitationRequest request,
        ServerCallContext context)
    {
        try
        {
            var command = new ResendInvitationCommand
            {
                InvitationId = Guid.Parse(request.InvitationId)
            };

            await _mediator.Send(command, context.CancellationToken);

            return new ResendInvitationResponse
            {
                IsSuccess = true,
                Message = "Invitation email resent successfully"
            };
        }
        catch (KeyNotFoundException)
        {
            throw new RpcException(new Status(StatusCode.NotFound,
                $"Invitation {request.InvitationId} not found"));
        }
        catch (InvalidOperationException ex)
        {
            throw new RpcException(new Status(StatusCode.FailedPrecondition, ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error resending invitation {InvitationId}", request.InvitationId);
            throw new RpcException(new Status(StatusCode.Internal,
                "An error occurred while resending invitation"));
        }
    }

    /// <summary>
    /// Revoke an invitation
    /// </summary>
    public override async Task<RevokeInvitationResponse> RevokeInvitation(
        RevokeInvitationRequest request,
        ServerCallContext context)
    {
        try
        {
            var command = new RevokeInvitationCommand
            {
                InvitationId = Guid.Parse(request.InvitationId),
                Reason = request.Reason
            };

            await _mediator.Send(command, context.CancellationToken);

            return new RevokeInvitationResponse
            {
                IsSuccess = true,
                Message = "Invitation revoked successfully"
            };
        }
        catch (KeyNotFoundException)
        {
            throw new RpcException(new Status(StatusCode.NotFound,
                $"Invitation {request.InvitationId} not found"));
        }
        catch (InvalidOperationException ex)
        {
            throw new RpcException(new Status(StatusCode.FailedPrecondition, ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error revoking invitation {InvitationId}", request.InvitationId);
            throw new RpcException(new Status(StatusCode.Internal,
                "An error occurred while revoking invitation"));
        }
    }

    /// <summary>
    /// Validate invitation token (before user logs in)
    /// </summary>
    public override async Task<InvitationValidationResponse> ValidateInvitationToken(
        ValidateInvitationTokenRequest request,
        ServerCallContext context)
    {
        try
        {
            var query = new ValidateInvitationTokenQuery
            {
                Token = request.Token
            };

            var result = await _mediator.Send(query, context.CancellationToken);

            var response = new InvitationValidationResponse
            {
                IsValid = result.IsValid,
                ErrorMessage = result.IsValid ? string.Empty : (result.ErrorMessage ?? "Invalid invitation"),
                InvitationId = result.InvitationId?.ToString() ?? string.Empty
            };

            return response;
        }
        catch (KeyNotFoundException)
        {
            throw new RpcException(new Status(StatusCode.NotFound, "Invitation not found"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating invitation token: {Token}", request.Token);
            throw new RpcException(new Status(StatusCode.Internal,
                "An error occurred while validating invitation"));
        }
    }

    /// <summary>
    /// List invitations by organization
    /// </summary>
    public override async Task<ListInvitationsResponse> ListInvitations(
        ListInvitationsRequest request,
        ServerCallContext context)
    {
        try
        {
            var query = new Identity.Application.Queries.BulkProvisioning.ListInvitations.ListInvitationsQuery
            {
                OrganizationId = request.OrganizationId,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };

            var result = await _mediator.Send(query, context.CancellationToken);

            var response = new ListInvitationsResponse
            {
                TotalCount = result.TotalCount,
                PageNumber = result.PageNumber,
                PageSize = result.PageSize
            };

            foreach (var item in result.Items)
            {
                response.Items.Add(new InvitationSummary
                {
                    InvitationId = item.InvitationId.ToString(),
                    InviteeEmail = item.InviteeEmail,
                    Accepted = item.Accepted,
                    InvitedAt = Google.Protobuf.WellKnownTypes.Timestamp.FromDateTime(
                        DateTime.SpecifyKind(item.InvitedAt, DateTimeKind.Utc))
                });
            }

            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error listing invitations for organization {OrganizationId}",
                request.OrganizationId);
            throw new RpcException(new Status(StatusCode.Internal,
                "An error occurred while retrieving invitations"));
        }
    }
}
