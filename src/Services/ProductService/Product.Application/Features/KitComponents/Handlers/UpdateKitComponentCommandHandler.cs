using MediatR;
using Product.Application.Common.Interfaces;
using Product.Application.Features.KitComponents.Commands;
using Shared.Protos.Product;

namespace Product.Application.Features.KitComponents.Handlers
{
    public class UpdateKitComponentCommandHandler : IRequestHandler<UpdateKitComponentCommand, KitComponentResponse>
    {
        private readonly IProductUnitOfWork _unitOfWork;

        public UpdateKitComponentCommandHandler(IProductUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<KitComponentResponse> Handle(UpdateKitComponentCommand request, CancellationToken cancellationToken)
        {
            var kitComponent = await _unitOfWork.KitComponents.FindByIdAsync(request.Id);
            if (kitComponent == null)
            {
                throw new KeyNotFoundException($"KitComponent with Id {request.Id} not found.");
            }
            if (request.Quantity.HasValue)
            {
                kitComponent.Quantity = request.Quantity.Value;
            }
            if (request.IsMainComponent.HasValue)
            {
                kitComponent.IsMainComponent = request.IsMainComponent.Value;
            }

            await _unitOfWork.KitComponents.UpdateAsync(kitComponent);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return new KitComponentResponse()
            {
                Id = kitComponent.Id,
                KitId = kitComponent.KitId,
                ComponentId = kitComponent.ComponentId,
                Quantity = kitComponent.Quantity,
                IsMainComponent = kitComponent.IsMainComponent
            };
        }
    }
}
