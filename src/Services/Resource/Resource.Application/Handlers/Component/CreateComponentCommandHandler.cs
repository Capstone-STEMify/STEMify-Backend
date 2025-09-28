using Contracts.Abstractions.Services;
using MediatR;
using Resource.Application.Commands.Component;
using Resource.Application.Common.Interfaces;
using Shared.DTOs.Cloudinary;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Component
{
    public class CreateComponentCommandHandler
        : IRequestHandler<CreateComponentCommand, ComponentResponse>
    {
        private readonly IResourceUnitOfWork _unitOfWork;
        private readonly ICloudinaryService _cloudinaryService;

        public CreateComponentCommandHandler(IResourceUnitOfWork unitOfWork, ICloudinaryService cloudinaryService)
        {
            _unitOfWork = unitOfWork;
            _cloudinaryService = cloudinaryService;
        }

        public async Task<ComponentResponse> Handle(
            CreateComponentCommand request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                string imageUrl = "";
                if (request.ImageBytes != null && request.ImageBytes.Length > 0)
                {
                    var uploadRequest = new UploadImageBytesRequest
                    {
                        FileBytes = request.ImageBytes,
                        FileName = $"{request.Name}-image",
                    };
                    imageUrl = (await _cloudinaryService.UploadImageAsync(uploadRequest)).AssetUrl;
                }

                var component = new Domain.Entities.Component
                {
                    KitId = request.KitId,
                    Name = request.Name,
                    ImageUrl = imageUrl,
                    Description = request.Description,
                    IsMainComponent = request.IsMainComponent,
                    Quantity = request.Quantity,
                };

                await _unitOfWork.Components.AddAsync(component, cancellationToken);

                var kit = await _unitOfWork.Kits.FindByIdAsync(request.KitId, cancellationToken);
                if (kit == null)
                {
                    throw new KeyNotFoundException($"Kit with ID {request.KitId} not found.");
                }
                kit.TotalComponents += 1;
                await _unitOfWork.Kits.UpdateAsync(kit, cancellationToken);

                await _unitOfWork.SaveChangesAsync(cancellationToken);

                return new ComponentResponse()
                {
                    Id = component.Id,
                    KitId = component.KitId,
                    ImageUrl = component.ImageUrl,
                    Name = component.Name,
                    Description = component.Description,
                    IsMainComponent = component.IsMainComponent,
                    Quantity = component.Quantity,
                };
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while creating the Component: {ex.Message}",
                    ex
                );
            }
        }
    }
}
