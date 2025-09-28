using Contracts.Abstractions.Services;
using MediatR;
using Resource.Application.Commands.Kit;
using Resource.Application.Common.Interfaces;
using Shared.DTOs.Cloudinary;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Kit
{
    public class CreateKitCommandHandler : IRequestHandler<CreateKitCommand, KitResponse>
    {
        private readonly IResourceUnitOfWork _unitOfWork;
        private readonly ICloudinaryService _cloudinaryService;

        public CreateKitCommandHandler(IResourceUnitOfWork unitOfWork, ICloudinaryService cloudinaryService)
        {
            _unitOfWork = unitOfWork;
            _cloudinaryService = cloudinaryService;
        }

        public async Task<KitResponse> Handle(CreateKitCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var kit = new Domain.Entities.Kit
                {
                    Name = request.Name,
                    Description = request.Description
                };

                kit.KitImages = await UploadKitImagesAsync(request, kit.Id, cancellationToken);

                await _unitOfWork.Kits.AddAsync(kit, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                return new KitResponse()
                {
                    Id = kit.Id,
                    Name = kit.Name,
                    Description = kit.Description,
                    TotalComponents = kit.TotalComponents,
                    CreatedDate = Google.Protobuf.WellKnownTypes.Timestamp.FromDateTimeOffset(
                        kit.CreatedDate
                    ),
                    LastModifiedDate =
                        kit.LastModifiedDate != null
                            ? Google.Protobuf.WellKnownTypes.Timestamp.FromDateTimeOffset(
                                kit.LastModifiedDate.Value
                            )
                            : null,
                };
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while creating the Kit: {ex.Message}",
                    ex
                );
            }
        }

        private async Task<List<Domain.Entities.KitImage>> UploadKitImagesAsync(
            CreateKitCommand request,
            int kitId,
            CancellationToken cancellationToken)
        {
            var kitImages = new List<Domain.Entities.KitImage>();

            if (request.Images == null || request.Images.Count == 0)
                return kitImages;

            foreach (var imageDto in request.Images)
            {
                if (imageDto?.ImageBytes == null || imageDto.ImageBytes.Length == 0)
                    continue;

                var uploadRequest = new UploadImageBytesRequest
                {
                    FileBytes = imageDto.ImageBytes,
                    FileName = $"{request.Name}-{Guid.NewGuid()}",
                };

                var imageUrl = (await _cloudinaryService.UploadImageAsync(uploadRequest)).AssetUrl;

                kitImages.Add(new Domain.Entities.KitImage
                {
                    KitId = kitId,
                    ImageUrl = imageUrl,
                    AltText = imageDto.AltText
                });
            }

            return kitImages;
        }
    }
}