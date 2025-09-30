using MediatR;
using Microsoft.Extensions.Logging;
using Product.Application.Common.Interfaces;
using Shared.Protos.Product;

namespace Product.Application.Features.PlanProducts.Commands.UpdatePlanProduct
{
    public class UpdatePlanProductCommandHandler : IRequestHandler<UpdatePlanProductCommand, GrpcPlanProductResponse>
    {
        private readonly IProductUnitOfWork _unitOfWork;
        private readonly ILogger<UpdatePlanProductCommandHandler> _logger;
        public UpdatePlanProductCommandHandler(IProductUnitOfWork unitOfWork, ILogger<UpdatePlanProductCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }
        public async Task<GrpcPlanProductResponse> Handle(UpdatePlanProductCommand request, CancellationToken cancellationToken)
        {
            var plan = await _unitOfWork.PlanProducts.FindByIdAsync(request.Id, cancellationToken);

            if (plan == null)
            {
                throw new KeyNotFoundException($"PlanProduct with ID {request.Id} not found.");
            }

            // Update optional fields if they have values
            if (request.MinSeats.HasValue)
                plan.MinSeats = request.MinSeats.Value;

            if (request.MaxSeats.HasValue)
                plan.MaxSeats = request.MaxSeats.Value;

            if (request.PricePerSeat.HasValue)
                plan.PricePerSeat = request.PricePerSeat.Value;

            if (request.BillingCycle.HasValue)
                plan.BillingCycle = request.BillingCycle.Value;

            if (request.Status.HasValue)
                plan.Status = request.Status.Value;

            if (request.AutoRenew.HasValue)
                plan.AutoRenew = request.AutoRenew.Value;

            if (request.HasFreeTrial.HasValue)
                plan.HasFreeTrial = request.HasFreeTrial.Value;

            if (request.AudienceType.HasValue)
                plan.AudienceType = request.AudienceType.Value;

            if (request.TrialPeriodInDays.HasValue)
                plan.TrialPeriodInDays = request.TrialPeriodInDays.Value;

            if (!string.IsNullOrWhiteSpace(request.Name))
                plan.Name = request.Name;

            if (!string.IsNullOrWhiteSpace(request.Description))
                plan.Description = request.Description;

            if (!string.IsNullOrWhiteSpace(request.ImageUrl))
                plan.ImageUrl = request.ImageUrl;

            plan.LastModifiedDate = DateTime.UtcNow;

            await _unitOfWork.PlanProducts.UpdateAsync(plan, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Updated PlanProduct {PlanId}", plan.Id);

            return new GrpcPlanProductResponse
            {
                Id = plan.Id,
                Name = plan.Name,
                Description = plan.Description,
                PricePerSeat = (long)plan.PricePerSeat,
                MinSeats = plan.MinSeats,
                MaxSeats = plan.MaxSeats,
                BillingCycle = plan.BillingCycle.ToString(),
                AutoRenew = plan.AutoRenew,
                HasFreeTrial = plan.HasFreeTrial,
                FreeTrialDays = plan.TrialPeriodInDays,
                ImageUrl = plan.ImageUrl,
                Status = plan.Status.ToString(),
                Sku = plan.Sku,
                AudienceType = plan.AudienceType.ToString()
            };
        }
    }
}
