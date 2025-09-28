using Contracts.Abstractions.Services;
using MediatR;
using Resource.Application.Commands.Component;
using Resource.Application.Common.Interfaces;
using Resource.Application.Specifications.Components;
using Shared.DTOs.Cloudinary;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Component
{
    public class UpdateComponentCommandHandler
        : IRequestHandler<UpdateComponentCommand, ComponentResponse>
    {
        private readonly IResourceUnitOfWork _unitOfWork;
        private readonly ICloudinaryService _cloudinaryService;

        public UpdateComponentCommandHandler(IResourceUnitOfWork unitOfWork, ICloudinaryService cloudinaryService)
        {
            _unitOfWork = unitOfWork;
            _cloudinaryService = cloudinaryService;
        }

        public async Task<ComponentResponse> Handle(
            UpdateComponentCommand request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var spec = new ComponentByIdSpecification(request.Id);
                var component = await _unitOfWork.Components.FirstOrDefaultAsync(
                    spec,
                    cancellationToken
                );
                if (component == null)
                    return null;

                if (!string.IsNullOrEmpty(request.Name))
                    component.Name = request.Name;

                if (!string.IsNullOrEmpty(request.Description))
                    component.Description = request.Description;

                if (request.Quantity.HasValue)
                    component.Quantity = request.Quantity.Value;

                if (request.IsMainComponent.HasValue)
                    component.IsMainComponent = request.IsMainComponent.Value;

                string imageUrl = component.ImageUrl;
                if (request.ImageBytes != null && request.ImageBytes.Length > 0)
                {
                    var uploadRequest = new UploadImageBytesRequest
                    {
                        FileBytes = request.ImageBytes,
                        FileName = $"{request.Name}-image",
                    };
                    imageUrl = (await _cloudinaryService.UploadImageAsync(uploadRequest)).AssetUrl;
                }
                component.ImageUrl = imageUrl;

                await _unitOfWork.Components.UpdateAsync(component, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                var response = new ComponentResponse()
                {
                    Id = component.Id,
                    KitId = component.KitId,
                    ImageUrl = component.ImageUrl,
                    Description = component.Description,
                    IsMainComponent = component.IsMainComponent,
                    Quantity = component.Quantity,
                    Name = component.Name,
                };

                return response;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while updating the Component: {ex.Message}",
                    ex
                );
            }
        }
    }
}
