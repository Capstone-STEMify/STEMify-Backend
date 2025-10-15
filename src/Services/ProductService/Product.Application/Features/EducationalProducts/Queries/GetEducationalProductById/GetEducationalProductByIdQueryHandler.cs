using MediatR;
using Microsoft.Extensions.Logging;
using Product.Application.Common.Interfaces;
using Shared.Protos.Product;

namespace Product.Application.Features.EducationalProducts.Queries.GetEducationalProductById
{
    public class GetEducationalProductByIdQueryHandler : IRequestHandler<GetEducationalProductByIdQuery, GrpcEducationalProductResponse>
    {
        private readonly IProductUnitOfWork _unitOfWork;
        private readonly ILogger<GetEducationalProductByIdQueryHandler> _logger;
        public GetEducationalProductByIdQueryHandler(
            IProductUnitOfWork unitOfWork,
            ILogger<GetEducationalProductByIdQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }
        public async Task<GrpcEducationalProductResponse> Handle(GetEducationalProductByIdQuery request, CancellationToken cancellationToken)
        {
            var educationalProduct = await _unitOfWork.EducationalProducts.FindByIdAsync(request.Id, cancellationToken);
            if (educationalProduct == null)
            {
                _logger.LogWarning("Educational product {EducationalProductId} not found", request.Id);
                throw new KeyNotFoundException($"Educational product with ID {request.Id} not found");
            }
            return new GrpcEducationalProductResponse
            {
                Id = educationalProduct.Id,
                ResourceId = educationalProduct.ResourceId,
                ResourceType = educationalProduct.ResourceType.ToString(),
                Price = (long)educationalProduct.Price,
                Name = educationalProduct.Name,
                Description = educationalProduct.Description,
                ImageUrl = educationalProduct.ImageUrl,
                Sku = educationalProduct.Sku,
                Status = educationalProduct.Status.ToString()
            };
        }
    }
}
