using MediatR;
using Microsoft.Extensions.Logging;
using Product.Application.Common.Interfaces;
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

            if (product is KitProduct kit)
            {
                price = kit.Price;
            }
            else if (product is EducationalProduct edu)
            {
                price = edu.Price;
            }
            else if (product is PlanProduct plan)
            {
                price = plan.PricePerSeat;
            }
            else
            {
                _logger.LogWarning("Unknown product type for product {ProductId}", request.Id);
            }
            return new ProductResponse
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = (long)price,
                ImageUrl = product.ImageUrl,
                Sku = product.Sku,
            };
        }
    }
}
