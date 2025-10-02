using MediatR;
using Microsoft.Extensions.Logging;
using Product.Application.Common.Interfaces;
using Shared.Exceptions;
using Shared.Protos.Product;

namespace Product.Application.Features.EducationalProducts.Commands.UpdateEducationalProduct
{
    public class UpdateEducationalProductCommandHandler : IRequestHandler<UpdateEducationalProductCommand, GrpcEducationalProductResponse>
    {
        private readonly IProductUnitOfWork _unitOfWork;
        private readonly ILogger<UpdateEducationalProductCommandHandler> _logger;

        public UpdateEducationalProductCommandHandler(
            IProductUnitOfWork unitOfWork,
            ILogger<UpdateEducationalProductCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }
        public async Task<GrpcEducationalProductResponse> Handle(UpdateEducationalProductCommand request, CancellationToken cancellationToken)
        {
            var product = await _unitOfWork.EducationalProducts.FindByIdAsync(request.Id, cancellationToken);

            if (product == null)
            {
                throw new NotFoundException($"Educational product with ID {request.Id} not found.");
            }

            if (request.Price.HasValue)
            {
                product.Price = request.Price.Value;
            }

            if (request.Status.HasValue)
            {
                product.Status = (Domain.Enums.EducationalProductStatus)request.Status.Value;
            }
            product.LastModifiedDate = DateTime.UtcNow;

            await _unitOfWork.EducationalProducts.UpdateAsync(product, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Educational product {EducationalProductId} updated successfully", product.Id);

            return new GrpcEducationalProductResponse
            {
                Id = product.Id,
                ResourceId = product.ResourceId,
                ResourceType = product.ResourceType.ToString(),
                Price = (long)product.Price,
                Name = product.Name,
                Description = product.Description,
                ImageUrl = product.ImageUrl,
                Sku = product.Sku,
                Status = product.Status.ToString(),
            };
        }
    }
}
