using MediatR;
using Microsoft.Extensions.Logging;
using Product.Application.Common.Interfaces;
using Shared.Protos.Product;

namespace Product.Application.Features.PlanProducts.Queries.GetPlanProductById
{
    public class GetPlanProductByIdQueryHandler : IRequestHandler<GetPlanProductByIdQuery, GrpcPlanProductResponse>
    {
        private readonly IProductUnitOfWork _unitOfWork;
        private readonly ILogger<GetPlanProductByIdQueryHandler> _logger;
        public GetPlanProductByIdQueryHandler(IProductUnitOfWork unitOfWork, ILogger<GetPlanProductByIdQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }
        public async Task<GrpcPlanProductResponse> Handle(GetPlanProductByIdQuery request, CancellationToken cancellationToken)
        {
            var plan = await _unitOfWork.PlanProducts.FindByIdAsync(request.Id, cancellationToken);
            if (plan == null)
            {
                _logger.LogWarning("Plan product with ID {PlanProductId} not found", request.Id);
                throw new KeyNotFoundException($"Plan product with ID {request.Id} not found.");
            }

            var response = new GrpcPlanProductResponse
            {
                Id = plan.Id,
                Name = plan.Name,
                Description = plan.Description,
                ImageUrl = plan.ImageUrl,
                MinSeats = plan.MinSeats,
                MaxSeats = plan.MaxSeats,
                PricePerSeat = (long)plan.PricePerSeat,
                BillingCycle = plan.BillingCycle.ToString(),
                Status = plan.Status.ToString(),
                AutoRenew = plan.AutoRenew,
                HasFreeTrial = plan.HasFreeTrial,
                FreeTrialDays = plan.TrialPeriodInDays,
                CreatedByUserId = plan.CreatedByUserId.ToString(),
                CreatedAt = plan.CreatedDate.ToString(),
                UpdatedAt = plan.LastModifiedDate?.ToString() ?? string.Empty,
                AudienceType = plan.AudienceType.ToString()
            };
            return response;
        }
    }
}
