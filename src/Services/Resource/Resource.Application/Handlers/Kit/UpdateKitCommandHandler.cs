using Contracts.Abstractions.Services;
using MediatR;
using Resource.Application.Commands.Kit;
using Resource.Application.Common.Interfaces;
using Resource.Application.Specifications.Kits;
using Shared.DTOs.Cloudinary;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Kit
{
    public class UpdateKitCommandHandler : IRequestHandler<UpdateKitCommand, KitResponse>
    {
        private readonly IResourceUnitOfWork _unitOfWork;
        private readonly ICloudinaryService _cloudinaryService;

        public UpdateKitCommandHandler(IResourceUnitOfWork unitOfWork, ICloudinaryService cloudinaryService)
        {
            _unitOfWork = unitOfWork;
            _cloudinaryService = cloudinaryService;
        }

        public async Task<KitResponse> Handle(
            UpdateKitCommand request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var spec = new KitByIdSpecification(request.Id);
                var kit = await _unitOfWork.Kits.FirstOrDefaultAsync(
                    spec,
                    cancellationToken
                );
                if (kit == null)
                    return null;

                if (!string.IsNullOrEmpty(request.Name))
                    kit.Name = request.Name;
                if (!string.IsNullOrEmpty(request.Description))
                    kit.Description = request.Description;

                if (request.Images != null && request.Images.Count > 0)
                {
                    foreach (var imageDto in request.Images)
                    {
                        if (imageDto?.ImageBytes == null || imageDto.ImageBytes.Length == 0)
                            continue;

                        var uploadRequest = new UploadImageBytesRequest
                        {
                            FileBytes = imageDto.ImageBytes,
                            FileName = $"{kit.Name}-{Guid.NewGuid()}",
                        };
                        var imageUrl = (await _cloudinaryService.UploadImageAsync(uploadRequest)).AssetUrl;

                        var newKitImage = new Domain.Entities.KitImage
                        {
                            KitId = kit.Id,
                            ImageUrl = imageUrl,
                            AltText = imageDto.AltText
                        };

                        await _unitOfWork.KitImages.AddAsync(newKitImage, cancellationToken);
                    }
                }

                await _unitOfWork.Kits.UpdateAsync(kit, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                var response = new KitResponse()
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

                return response;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while updating the Kit: {ex.Message}",
                    ex
                );
            }
        }
    }
}