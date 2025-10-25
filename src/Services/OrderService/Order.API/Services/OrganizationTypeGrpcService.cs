using Grpc.Core;
using MediatR;
using Order.Application.Queries.OrganizationTypes.GetOrganizationTypeList;
using Shared.Enums;
using Shared.Protos.Order;

namespace Order.API.Services
{
    public class OrganizationTypeGrpcService : GrpcOrganizationTypeService.GrpcOrganizationTypeServiceBase
    {
        private readonly IMediator _mediator;

        public OrganizationTypeGrpcService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public override async Task<GrpcPagedOrganizationTypeResponse> GetPagedOrganizationType(
            GetOrganizationTypeParams request,
            ServerCallContext context
        )
        {
            var query = new GetOrganizationTypeListQuery
            {
                Search = request.Search,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                OrderBy = request.OrderBy,
                IsDescending = request.SortDirection != null && request.SortDirection == SortDirection.Desc.ToString(),
            };
            var result = await _mediator.Send(query);

            return result;
        }
    }
}