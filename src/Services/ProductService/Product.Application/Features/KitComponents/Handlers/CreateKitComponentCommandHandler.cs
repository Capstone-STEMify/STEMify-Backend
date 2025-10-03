using Contracts.Abstractions.Services;
using MediatR;
using Product.Application.Common.Interfaces;
using Product.Application.Features.KitComponents.Commands;
using Shared.Protos.Product;

namespace Product.Application.Features.KitComponents.Handlers
{
    public class CreateKitComponentCommandHandler : IRequestHandler<CreateKitComponentCommand, KitComponentResponse>
    {
        private readonly IProductUnitOfWork _unitOfWork;

        public CreateKitComponentCommandHandler(IProductUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<KitComponentResponse> Handle(CreateKitComponentCommand request, CancellationToken cancellationToken)
        {
            var kit = await _unitOfWork.KitProducts.FindByIdAsync(request.KitId, cancellationToken);
            if (kit == null)
            {
                throw new KeyNotFoundException($"Kit with Id {request.KitId} not found.");
            }
            var component = await _unitOfWork.KitProducts.FindByIdAsync(request.ComponentId, cancellationToken);
            if (component == null)
            {
                throw new KeyNotFoundException($"Component with Id {request.ComponentId} not found.");
            }
            var kitComponent = new Domain.Entities.KitComponent
            {
                KitId = request.KitId,
                ComponentId = request.ComponentId,
                Quantity = request.Quantity,
                IsMainComponent = request.IsMainComponent
            };
            await _unitOfWork.KitComponents.AddAsync(kitComponent, cancellationToken);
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
