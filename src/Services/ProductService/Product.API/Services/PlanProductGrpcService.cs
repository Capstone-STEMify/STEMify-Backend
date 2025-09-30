using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using MediatR;
using Product.Application.Features.PlanProducts.Commands.CreatePlanProduct;
using Product.Application.Features.PlanProducts.Commands.DeletePlanProduct;
using Product.Application.Features.PlanProducts.Commands.UpdatePlanProduct;
using Product.Application.Features.PlanProducts.Queries.GetPlanProductById;
using Product.Application.Features.PlanProducts.Queries.GetPlanProductList;
using Product.Domain.Enums;
using Shared.Enums;
using Shared.Protos.Product;

namespace Product.API.Services
{
    public class PlanProductGrpcService : GrpcPlanProduct.GrpcPlanProductBase
    {
        private readonly IMediator _mediator;
        public PlanProductGrpcService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public override async Task<GrpcPagedPlanProductsResponse> GetPagedPlanProducts
            (GetPlanProductParams request, ServerCallContext context)
        {
            var query = new GetPlanProductListQuery
            {
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                Search = request.Search,
                OrderBy = request.OrderBy,
                IsDescending = request.SortDirection != null && request.SortDirection == SortDirection.Desc.ToString(),
                Status = System.Enum.TryParse<Domain.Enums.PlanProductStatus>(request.Status, out var status)
                                ? status : null,
                AudienceType = System.Enum.TryParse<Domain.Enums.AudienceType>(request.AudienceType, out var audienceType)
                                ? audienceType : null,
            };
            return await _mediator.Send(query);
        }

        public override async Task<GrpcPlanProductResponse> GetPlanProductById
            (GetPlanProductRequest request, ServerCallContext context)
        {
            var query = new GetPlanProductByIdQuery
            {
                Id = request.Id
            };
            var result = await _mediator.Send(query);
            return result;
        }

        public override async Task<GrpcPlanProductResponse> CreatePlanProduct
            (CreatePlanProductRequest request, ServerCallContext context)
        {
            var command = new CreatePlanProductCommand
            {
                CreatedByUserId = request.CreatedByUserId,
                PricePerSeat = request.PricePerSeat,
                AudienceType = System.Enum.Parse<AudienceType>(request.AudienceType),
                AutoRenew = request.AutoRenew,
                BillingCycle = System.Enum.Parse<Domain.Enums.BillingCycle>(request.BillingCycle),
                Description = request.Description,
                HasFreeTrial = request.HasFreeTrial,
                ImageUrl = request.ImageUrl,
                MaxSeats = request.MaxSeats,
                MinSeats = request.MinSeats,
                Name = request.Name,
                TrialPeriodInDays = request.FreeTrialDays,
            };
            var result = await _mediator.Send(command);
            return result;
        }

        public override async Task<Empty> DeletePlanProduct
            (DeletePlanProductRequest request, ServerCallContext context)
        {
            var command = new DeletePlanProductCommand
            {
                Id = request.Id
            };
            await _mediator.Send(command);
            return new Empty();
        }

        public override async Task<GrpcPlanProductResponse> UpdatePlanProduct(UpdatePlanProductRequest request, ServerCallContext context)
        {
            var query = new UpdatePlanProductCommand
            {
                Id = request.Id,
                PricePerSeat = request.PricePerSeat,
                AudienceType = System.Enum.TryParse<Domain.Enums.AudienceType>(request.AudienceType, out var audienceType)
                                ? audienceType : null,
                BillingCycle = System.Enum.TryParse<Domain.Enums.BillingCycle>(request.BillingCycle, out var billingCycle)
                                ? billingCycle : null,
                Status = System.Enum.TryParse<Domain.Enums.PlanProductStatus>(request.Status, out var status)
                                ? status : null,
                Description = request.Description,
                HasFreeTrial = request.HasFreeTrial,
                ImageUrl = request.ImageUrl,
                MaxSeats = request.MaxSeats,
                MinSeats = request.MinSeats,
                Name = request.Name,
                TrialPeriodInDays = request.FreeTrialDays,
            };
            var result = await _mediator.Send(query);
            return result;
        }
    }
}
