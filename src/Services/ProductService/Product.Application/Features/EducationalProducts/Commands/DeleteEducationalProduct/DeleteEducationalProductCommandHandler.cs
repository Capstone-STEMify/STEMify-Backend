using MediatR;
using Microsoft.Extensions.Logging;
using Product.Application.Common.Interfaces;
using Product.Application.Features.EducationalProducts.Commands.DeleteKitProduct;
using Shared.Exceptions;

namespace Product.Application.Features.EducationalProducts.Commands.DeleteEducationalProduct
{
    public class DeleteEducationalProductCommandHandler : IRequestHandler<DeleteEducationalProductCommand, bool>
    {
        private readonly IProductUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteEducationalProductCommandHandler> _logger;
        public DeleteEducationalProductCommandHandler(
            IProductUnitOfWork unitOfWork,
            ILogger<DeleteEducationalProductCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(DeleteEducationalProductCommand request, CancellationToken cancellationToken)
        {
            var product = await _unitOfWork.EducationalProducts.FindByIdAsync(request.Id, cancellationToken);

            if (product == null)
            {
                throw new NotFoundException($"Educational product with ID {request.Id} not found.");
            }

            product.Status = Domain.Enums.EducationalProductStatus.Archived;
            await _unitOfWork.EducationalProducts.UpdateAsync(product, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Educational product {EducationalProductId} deleted successfully", product.Id);
            return true;
        }
    }
}
