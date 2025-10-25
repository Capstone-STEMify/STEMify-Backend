using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using MediatR;
using Order.Application.Commands.OrganizationSubscriptionOrders.CreateOrganizationSubscriptionOrder;
using Order.Application.Commands.OrganizationSubscriptionOrders.DeleteOrganizationSubscriptionOrder;
using Order.Application.Commands.OrganizationSubscriptionOrders.UpdateOrganizationSubscriptionOrder;
using Order.Application.Queries.OrganizationSubscriptionOrders.GetOrganizationSubscriptionOrderById;
using Order.Application.Queries.OrganizationSubscriptionOrders.GetOrganizationSubscriptionOrderList;
using Shared.Enums;
using Shared.Protos.Order;

namespace Order.API.Services
{
    public class OrganizationSubscriptionOrderGrpcService : GrpcOrganizationSubscriptionOrderService.GrpcOrganizationSubscriptionOrderServiceBase
    {
        private readonly IMediator _mediator;

        public OrganizationSubscriptionOrderGrpcService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public override async Task<GrpcOrganizationSubscriptionOrderModel> CreateOrganizationSubscriptionOrder(
            CreateOrganizationSubscriptionOrderRequest request,
            ServerCallContext context
        )
        {
            var command = new CreateOrganizationSubscriptionOrderCommand
            {
                ContractId = request.ContractId,
                OrganizationId = request.OrganizationId,
                PlanBillingCycleId = request.PlanBillingCycleId,
                ParentSubscriptionId = request.ParentSubscriptionId,
                CurriculumIds = request.CurriculumIds.ToList(),
                DiscountPercent = (decimal)request.DiscountPercent,
                EndDate = request.EndDate.ToDateTime(),
                GrossAmount = (decimal)request.GrossAmount,
                MaxStudentSeats = request.MaxStudentSeats,
                MaxTeacherSeats = request.MaxTeacherSeats,
                NetAmount = (decimal)request.NetAmount,
                PlanName = request.PlanName,
                StartDate = request.StartDate.ToDateTime()
            };

            var result = await _mediator.Send(command);
            return result;
        }

        public override async Task<GrpcOrganizationSubscriptionOrderDetail> GetOrganizationSubscriptionOrderById(
            GetOrganizationSubscriptionOrderRequest request,
            ServerCallContext context
        )
        {
            var query = new GetOrganizationSubscriptionOrderByIdQuery
            {
                Id = request.Id
            };
            var result = await _mediator.Send(query);

            return result;
        }

        public override async Task<GrpcOrganizationSubscriptionOrderModel> UpdateOrganizationSubscriptionOrder(
            UpdateOrganizationSubscriptionOrderRequest request,
            ServerCallContext context
        )
        {
            var command = new UpdateOrganizationSubscriptionOrderCommand
            {
                Id = request.Id,
                NetAmount = request.GrossAmount.HasValue ? (decimal?)request.GrossAmount.Value : null,
                GrossAmount = request.GrossAmount.HasValue ? (decimal?)request.GrossAmount.Value : null,
                DiscountPercent = request.DiscountPercent.HasValue ? (decimal?)request.DiscountPercent.Value : null,
                MaxStudentSeats = request.MaxStudentSeats,
                MaxTeacherSeats = request.MaxTeacherSeats,
                CurriculumIds = request.CurriculumIds.ToList(),
                StartDate = request.StartDate != null ? request.StartDate.ToDateTime() : null,
                EndDate = request.EndDate != null ? request.EndDate.ToDateTime() : null,
                PlanName = string.IsNullOrEmpty(request.PlanName) ? null : request.PlanName,
                Status = request.Status != Shared.Protos.Order.OrganizationSubscriptionOrderStatus.Unspecified
                    ? (Domain.Enums.OrganizationSubscriptionOrderStatus)request.Status
                    : null
            };

            var result = await _mediator.Send(command);
            return result;
        }

        public override async Task<Empty> DeleteOrganizationSubscriptionOrder(
            DeleteOrganizationSubscriptionOrderRequest request,
            ServerCallContext context
        )
        {
            var command = new DeleteOrganizationSubscriptionOrderCommand { Id = request.Id };
            await _mediator.Send(command);

            return new Empty();
        }

        public override async Task<GrpcPagedOrganizationSubscriptionOrderResponse> GetPagedOrganizationSubscriptionOrder(
            GetOrganizationSubscriptionOrderParams request,
            ServerCallContext context
        )
        {
            var query = new GetOrganizationSubscriptionOrderListQuery
            {
                Search = request.Search,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                OrderBy = request.OrderBy,
                IsDescending = request.SortDirection != null && request.SortDirection == SortDirection.Desc.ToString(),
                ContractId = request.ContractId,
                OrganizationId = request.OrganizationId,
                ParentSubscriptionId = request.ParentSubscriptionId,
                PlanBillingCycleId = request.PlanBillingCycleId,
                Status = request.Status != Shared.Protos.Order.OrganizationSubscriptionOrderStatus.Unspecified
                    ? (Domain.Enums.OrganizationSubscriptionOrderStatus?)request.Status
                    : null
            };
            var result = await _mediator.Send(query);

            return result;
        }
    }
}