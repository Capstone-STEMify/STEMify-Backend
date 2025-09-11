using Contracts.Abstractions.Services;
using MediatR;
using Resource.Application.Commands.KitImage;
using Resource.Application.Common.Interfaces;
using Resource.Application.Specifications.KitImages;
using Shared.DTOs.Cloudinary;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.KitImage
{
    public class UpdateKitImageCommandHandler
        : IRequestHandler<UpdateKitImageCommand, KitImageResponse>
    {
        private readonly IResourceUnitOfWork _unitOfWork;
        private readonly ICloudinaryService _cloudinaryService;

        public UpdateKitImageCommandHandler(IResourceUnitOfWork unitOfWork, ICloudinaryService cloudinaryService)
        {
            _unitOfWork = unitOfWork;
            _cloudinaryService = cloudinaryService;
        }

        public async Task<KitImageResponse> Handle(
            UpdateKitImageCommand request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var spec = new KitImageByIdSpecification(request.Id);
                var kitImage = await _unitOfWork.KitImages.FirstOrDefaultAsync(
                    spec,
                    cancellationToken
                );
                if (kitImage == null)
                    return null;

                if (!string.IsNullOrEmpty(request.AltText))
                    kitImage.AltText = request.AltText;

                string imageUrl = kitImage.ImageUrl;
                if (request.ImageBytes != null && request.ImageBytes.Length > 0)
                {
                    var uploadRequest = new UploadImageBytesRequest
                    {
                        FileBytes = request.ImageBytes,
                        FileName = $"{request.AltText}-image",
                        ContentType = "image/jpeg",
                    };
                    imageUrl = await _cloudinaryService.UploadImageAsync(uploadRequest);
                }
                kitImage.ImageUrl = imageUrl;

                await _unitOfWork.KitImages.UpdateAsync(kitImage, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                var response = new KitImageResponse()
                {
                    Id = kitImage.Id,
                    KitId = kitImage.KitId,
                    ImageUrl = kitImage.ImageUrl,
                    AltText = kitImage.AltText
                };

                return response;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while updating the KitImage: {ex.Message}",
                    ex
                );
            }
        }
    }
}
