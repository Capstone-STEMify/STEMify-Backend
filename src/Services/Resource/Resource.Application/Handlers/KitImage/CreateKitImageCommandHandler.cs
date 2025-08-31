using Contracts.Abstractions.Services;
using MediatR;
using Resource.Application.Commands.KitImage;
using Resource.Application.Common.Interfaces;
using Shared.DTOs.Cloudinary;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.KitImage
{
    public class CreateKitImageCommandHandler
        : IRequestHandler<CreateKitImageCommand, KitImageResponse>
    {
        private readonly IResourceUnitOfWork _unitOfWork;
        private readonly ICloudinaryService _cloudinaryService;

        public CreateKitImageCommandHandler(IResourceUnitOfWork unitOfWork, ICloudinaryService cloudinaryService)
        {
            _unitOfWork = unitOfWork;
            _cloudinaryService = cloudinaryService;
        }

        public async Task<KitImageResponse> Handle(
            CreateKitImageCommand request,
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
                        FileName = $"{request.AltText}-image",
                        ContentType = "image/jpeg",
                    };
                    imageUrl = await _cloudinaryService.UploadImageAsync(uploadRequest);
                }

                var kit = new Domain.Entities.KitImage 
                { 
                    KitId = request.KitId,
                    ImageUrl = imageUrl, 
                    AltText = request.AltText
                };

                await _unitOfWork.KitImages.AddAsync(kit, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                return new KitImageResponse() 
                { 
                    Id = kit.Id,
                    KitId = kit.KitId,
                    ImageUrl = kit.ImageUrl,
                    AltText = kit.AltText
                };
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while creating the KitImage: {ex.Message}",
                    ex
                );
            }
        }
    }
}
