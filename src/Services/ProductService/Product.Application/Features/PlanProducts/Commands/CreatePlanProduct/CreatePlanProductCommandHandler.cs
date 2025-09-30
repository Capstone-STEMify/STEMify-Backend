using MediatR;
using Product.Application.Common.Interfaces;
using Product.Application.Common.Interfaces.Cache;
using Shared.Protos.Product;

namespace Product.Application.Features.PlanProducts.Commands.CreatePlanProduct
{
    public class CreatePlanProductCommandHandler : IRequestHandler<CreatePlanProductCommand, GrpcPlanProductResponse>
    {
        private readonly IProductUnitOfWork _unitOfWork;
        private readonly IUserCacheService _userCache;
        public CreatePlanProductCommandHandler(
            IProductUnitOfWork unitOfWork,
            IUserCacheService userCache)
        {
            _unitOfWork = unitOfWork;
            _userCache = userCache;
        }
        public async Task<GrpcPlanProductResponse> Handle(CreatePlanProductCommand request, CancellationToken cancellationToken)
        {
            var user = await _userCache.GetByIdAsync(Guid.Parse(request.CreatedByUserId), cancellationToken);

            var planProduct = new Domain.Entities.PlanProduct
            {
                MinSeats = request.MinSeats,
                MaxSeats = request.MaxSeats,
                PricePerSeat = request.PricePerSeat,
                BillingCycle = request.BillingCycle,
                AutoRenew = request.AutoRenew,
                HasFreeTrial = request.HasFreeTrial,
                TrialPeriodInDays = request.HasFreeTrial ? request.TrialPeriodInDays : null,
                CreatedByUserId = Guid.Parse(request.CreatedByUserId),
                CreatedDate = DateTime.UtcNow,
                Sku = $"PLAN-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}",
                Name = request.Name,
                Description = request.Description,
                ImageUrl = request.ImageUrl,
                AudienceType = request.AudienceType
            };

            await _unitOfWork.PlanProducts.AddAsync(planProduct, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return new GrpcPlanProductResponse
            {
                Id = planProduct.Id,
                MinSeats = planProduct.MinSeats,
                MaxSeats = planProduct.MaxSeats,
                PricePerSeat = (long)planProduct.PricePerSeat,
                BillingCycle = planProduct.BillingCycle.ToString(),
                AutoRenew = planProduct.AutoRenew,
                HasFreeTrial = planProduct.HasFreeTrial,
                FreeTrialDays = planProduct.TrialPeriodInDays ?? 0,
                Status = planProduct.Status.ToString(),
                CreatedByUserId = planProduct.CreatedByUserId.ToString(),
                Sku = planProduct.Sku,
                Name = planProduct.Name,
                Description = planProduct.Description,
                ImageUrl = planProduct.ImageUrl ?? string.Empty,
                AudienceType = planProduct.AudienceType.ToString()
            };
        }
    }
}
