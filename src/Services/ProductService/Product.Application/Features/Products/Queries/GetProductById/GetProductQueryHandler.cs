using MediatR;
using Microsoft.Extensions.Logging;
using Product.Application.Common.Interfaces;
using Product.Application.Specifications;
using Product.Domain.Entities;
using Shared.Protos.Product;

namespace Product.Application.Features.Products.Queries.GetProductById
{
    public class GetProductQueryHandler : IRequestHandler<GetProductQuery, ProductResponse>
    {
        private readonly IProductUnitOfWork _unitOfWork;
        private readonly ILogger<GetProductQueryHandler> _logger;

        public GetProductQueryHandler(
            IProductUnitOfWork unitOfWork,
            ILogger<GetProductQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ProductResponse> Handle(GetProductQuery request, CancellationToken cancellationToken)
        {
            var product = await _unitOfWork.Products.FindByIdAsync(request.Id, cancellationToken);
            if (product == null)
            {
                _logger.LogWarning("Product {ProductId} not found", request.Id);
                throw new KeyNotFoundException($"Product with ID {request.Id} not found");
            }

            decimal price = 0;
            var response = new ProductResponse
            {
                Id = product.Id,
                Name = product.Name ?? "",
                Description = product.Description ?? "",
                ImageUrl = product.ImageUrl ?? "",
                Sku = product.Sku ?? "",
            };

            if (product is PlanProduct plan)
            {
                response.Type = "Plan";
                response.PlanProduct = new PlanProductDetails
                {
                    MinSeats = plan.MinSeats,
                    MaxSeats = plan.MaxSeats,
                    PricePerSeat = (double)plan.PricePerSeat,
                    BillingCycle = plan.BillingCycle.ToString(),
                    AutoRenew = plan.AutoRenew,
                    HasFreeTrial = plan.HasFreeTrial,
                    TrialPeriodInDays = plan.TrialPeriodInDays ?? 0,
                    Status = plan.Status.ToString(),
                    AudienceType = plan.AudienceType.ToString()
                };
                price = plan.PricePerSeat;
            }
            else if (product is KitProduct kit)
            {
                response.Type = "Kit";
                var spec = new KitByIdSpecification(product.Id);
                var kitDetail = await _unitOfWork.KitProducts.FirstOrDefaultAsync(spec, cancellationToken);
                response.ImageUrl = kitDetail?.KitImages.FirstOrDefault()?.ImageUrl ?? response.ImageUrl;
                response.KitProduct = new KitProductDetails
                {
                    KitId = kit.KitId,
                    Price = (double)kit.Price,
                    StockQuantity = kit.StockQuantity,
                    Weight = (double)kit.Weight,
                    Dimensions = kit.Dimensions ?? "",
                    IsPreOrder = kit.IsPreOrder,
                    AgeRangeId = kit.AgeRangeId,
                    Status = kit.Status.ToString()
                };
                price = kit.Price;
            }
            else if (product is EducationalProduct edu)
            {
                response.Type = "Educational";
                response.EducationalProduct = new EducationalProductDetails
                {
                    ResourceId = edu.ResourceId,
                    ResourceType = edu.ResourceType.ToString(),
                    Price = (double)edu.Price,
                    Status = edu.Status.ToString()
                };
                price = edu.Price;
            }
            else
            {
                response.Type = "Unknown";
                _logger.LogWarning("Unknown product type for product {ProductId}", request.Id);
            }
            response.Price = (double)price;

            return response;
        }
    }
}