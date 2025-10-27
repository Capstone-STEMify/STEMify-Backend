using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using MediatR;
using Order.Application.Commands.LicenseAssignments.CreateLicenseAssignment;
using Order.Application.Commands.LicenseAssignments.DeleteLicenseAssignment;
using Order.Application.Commands.LicenseAssignments.UpdateLicenseAssignment;
using Order.Application.Queries.LicenseAssignments.GetLicenseAssignmentById;
using Order.Application.Queries.LicenseAssignments.GetLicenseAssignmentList;
using Shared.Enums;
using Shared.Protos.Order;

namespace Order.API.Services
{
    public class LicenseAssignmentGrpcService : GrpcLicenseAssignmentService.GrpcLicenseAssignmentServiceBase
    {
        private readonly IMediator _mediator;

        public LicenseAssignmentGrpcService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public override async Task<GrpcLicenseAssignmentResponse> CreateLicenseAssignment(
            CreateLicenseAssignmentRequest request,
            ServerCallContext context
        )
        {
            var command = new CreateLicenseAssignmentCommand
            {
                LicenseType = (Domain.Enums.LicenseType)request.Type,
                SubscriptionOrderId = request.OrganizationSubscriptionOrderId,
                UserId = request.UserId
            };

            var result = await _mediator.Send(command);
            return new GrpcLicenseAssignmentResponse { LicenseAssignment = result };
        }

        public override async Task<GrpcLicenseAssignmentDetail> GetLicenseAssignmentById(
            GetLicenseAssignmentRequest request,
            ServerCallContext context
        )
        {
            var query = new GetLicenseAssignmentByIdQuery
            {
                Id = request.Id
            };
            var result = await _mediator.Send(query);

            return result;
        }

        public override async Task<GrpcLicenseAssignmentResponse> UpdateLicenseAssignment(
            UpdateLicenseAssignmentRequest request,
            ServerCallContext context
        )
        {
            var command = new UpdateLicenseAssignmentCommand
            {
                Id = request.Id,
                Status = request.Status != Shared.Protos.Order.LicenseAssignmentStatus.LicenseStatusUnspecified
                    ? (Domain.Enums.LicenseAssignmentStatus)request.Status
                    : null
            };

            var result = await _mediator.Send(command);
            return new GrpcLicenseAssignmentResponse { LicenseAssignment = result };
        }

        public override async Task<Empty> DeleteLicenseAssignment(
            DeleteLicenseAssignmentRequest request,
            ServerCallContext context
        )
        {
            var command = new DeleteLicenseAssignmentCommand { Id = request.Id };
            await _mediator.Send(command);

            return new Empty();
        }

        public override async Task<GrpcPagedLicenseAssignmentResponse> GetPagedLicenseAssignment(
            GetLicenseAssignmentParams request,
            ServerCallContext context
        )
        {
            var query = new GetLicenseAssignmentListQuery
            {
                Search = request.Search,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                OrderBy = request.OrderBy,
                IsDescending = request.SortDirection != null && request.SortDirection == SortDirection.Desc.ToString(),
                OrganizationSubscriptionOrderId = request.OrganizationSubscriptionOrderId,
                UserId = request.UserId,
                Type = request.Type != Shared.Protos.Order.LicenseType.Unspecified
                    ? (Domain.Enums.LicenseType?)request.Type
                    : null,
                Status = request.Status != Shared.Protos.Order.LicenseAssignmentStatus.LicenseStatusUnspecified
                    ? (Domain.Enums.LicenseAssignmentStatus?)request.Status
                    : null
            };
            var result = await _mediator.Send(query);

            return result;
        }
    }
}