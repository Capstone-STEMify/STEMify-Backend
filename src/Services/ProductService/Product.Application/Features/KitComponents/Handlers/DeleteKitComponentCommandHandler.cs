using MediatR;
using Product.Application.Common.Interfaces;
using Product.Application.Features.KitComponents.Commands;

namespace Product.Application.Features.KitComponents.Handlers
{
    public class DeleteKitComponentCommandHandler : IRequestHandler<DeleteKitComponentCommand,bool>
    {
        private readonly IProductUnitOfWork _unitOfWork;

        public DeleteKitComponentCommandHandler(IProductUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(DeleteKitComponentCommand request, CancellationToken cancellationToken)
        {
            var kitComponent = await _unitOfWork.KitComponents.FindByIdAsync(request.Id);
            if (kitComponent == null)
            {
                throw new KeyNotFoundException($"KitComponent with Id {request.Id} not found.");
            }
            await _unitOfWork.KitComponents.DeleteAsync(kitComponent);
            return (await _unitOfWork.SaveChangesAsync(cancellationToken)) > 0;
        }
    }
}
