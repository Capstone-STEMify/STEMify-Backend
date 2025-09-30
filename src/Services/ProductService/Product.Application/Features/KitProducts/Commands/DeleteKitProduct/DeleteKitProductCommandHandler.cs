using Product.Application.Common.Interfaces;

namespace Product.Application.Features.KitProducts.Commands.DeleteKitProduct
{
    public class DeleteKitProductCommandHandler
    {
        private readonly IProductUnitOfWork _unitOfWork;

        public DeleteKitProductCommandHandler(IProductUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(DeleteKitProductCommand request, CancellationToken cancellationToken)
        {
            var kit = await _unitOfWork.KitProducts.FindByIdAsync(
                request.Id,
                cancellationToken
            );
            if (kit == null)
                throw new KeyNotFoundException($"Kit with ID {request.Id} not found.");

            kit.Status = Domain.Enums.KitProductStatus.Archived;
            await _unitOfWork.KitProducts.UpdateAsync(kit, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
