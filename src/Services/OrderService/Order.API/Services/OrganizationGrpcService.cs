using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using MediatR;
using Order.Application.Commands.Organizations.CreateOrganization;
using Order.Application.Commands.Organizations.DeleteOrganization;
using Order.Application.Commands.Organizations.UpdateOrganization;
using Order.Application.Queries.Organizations.GetOrganizationById;
using Order.Application.Queries.Organizations.GetOrganizationList;
using Shared.Enums;
using Shared.Protos.Order;

namespace Order.API.Services
{
    public class OrganizationGrpcService : GrpcOrganizationService.GrpcOrganizationServiceBase
    {
        private readonly IMediator _mediator;

        public OrganizationGrpcService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public override async Task<GrpcOrganizationResponse> CreateOrganization(
            CreateOrganizationRequest request,
            ServerCallContext context
        )
        {
            var command = new CreateOrganizationCommand
            {
                Name = request.Name,
                Description = request.Description,
                ImageBytes = request.Image?.ToByteArray(),
                OrganizationTypeId = request.OrganizationTypeId
            };

            var result = await _mediator.Send(command);
            return new GrpcOrganizationResponse { Organization = result };
        }

        public override async Task<GrpcOrganizationDetail> GetOrganizationById(
            GetOrganizationRequest request,
            ServerCallContext context
        )
        {
            var query = new GetOrganizationByIdQuery
            {
                Id = request.Id
            };
            var result = await _mediator.Send(query);

            return result;
        }

        public override async Task<GrpcOrganizationResponse> UpdateOrganization(
            UpdateOrganizationRequest request,
            ServerCallContext context
        )
        {
            var command = new UpdateOrganizationCommand
            {
                Id = request.Id,
                Name = request.Name,
                Description = request.Description,
                ImageBytes = request.Image?.ToByteArray(),
                OrganizationTypeId = request.OrganizationTypeId,
                Status = request.Status != Shared.Protos.Order.OrganizationStatus.Unspecified
                    ? (Domain.Enums.OrganizationStatus)request.Status
                    : null
            };

            var result = await _mediator.Send(command);
            return new GrpcOrganizationResponse { Organization = result };
        }

        public override async Task<Empty> DeleteOrganization(
            DeleteOrganizationRequest request,
            ServerCallContext context
        )
        {
            var command = new DeleteOrganizationCommand { Id = request.Id };
            await _mediator.Send(command);

            return new Empty();
        }

        public override async Task<GrpcPagedOrganizationResponse> GetPagedOrganization(
            GetOrganizationParams request,
            ServerCallContext context
        )
        {
            var query = new GetOrganizationListQuery
            {
                Search = request.Search,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                OrderBy = request.OrderBy,
                IsDescending = request.SortDirection != null && request.SortDirection == SortDirection.Desc.ToString(),
                OrganizationTypeId = request.OrganizationTypeId,
                Status = request.Status != Shared.Protos.Order.OrganizationStatus.Unspecified
                    ? (Domain.Enums.OrganizationStatus?)request.Status
                    : null
            };
            var result = await _mediator.Send(query);

            return result;
        }
    }
}