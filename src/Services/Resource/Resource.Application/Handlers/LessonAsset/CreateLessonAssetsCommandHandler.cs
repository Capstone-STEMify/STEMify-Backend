using Contracts.Abstractions.Services;
using MediatR;
using Resource.Application.Commands.LessonAsset;
using Resource.Application.Common.Interfaces;
using Shared.DTOs.Cloudinary;
using Shared.Helper;

namespace Resource.Application.Handlers.LessonAsset
{
    public class CreateLessonAssetsCommandHandler : IRequestHandler<CreateLessonAssetsCommand, bool>
    {
        private readonly IResourceUnitOfWork _unitOfWork;
        private readonly ICloudinaryService _cloudinaryService;
        public CreateLessonAssetsCommandHandler(
            IResourceUnitOfWork unitOfWork,
            ICloudinaryService cloudinaryService
        )
        {
            _unitOfWork = unitOfWork;
            _cloudinaryService = cloudinaryService;
        }
        public async Task<bool> Handle(CreateLessonAssetsCommand request, CancellationToken cancellationToken)
        {
            var lesson = await _unitOfWork.Lessons.FindByIdAsync(request.Assets.First().LessonId, cancellationToken);
            if (lesson == null)
            {
                throw new KeyNotFoundException($"Lesson with ID {request.Assets.First().LessonId} not found.");
            }

            var assetsList = new List<Domain.Entities.LessonAsset>();

            foreach (var asset in request.Assets)
            {
                var extension = Path.GetExtension(asset.Name)?.ToLowerInvariant();

                UploadAssetResponse uploadAssetReponse;

                if (FileTypeHelper.IsImage(asset.AssetBytes))
                {
                    uploadAssetReponse = await _cloudinaryService.UploadImageAsync(new UploadImageBytesRequest
                    {
                        FileBytes = asset.AssetBytes,
                        FileName = asset.Name,
                    });
                }
                else if (FileTypeHelper.IsVideo(asset.AssetBytes))
                {
                    uploadAssetReponse = await _cloudinaryService.UploadVideoAsync(new UploadVideoBytesRequest
                    {
                        FileBytes = asset.AssetBytes,
                        FileName = asset.Name
                    });
                }
                else if (FileTypeHelper.IsDocument(asset.AssetBytes))
                {
                    uploadAssetReponse = await _cloudinaryService.UploadDocumentAsync(new UploadDocumentBytesRequest
                    {
                        FileBytes = asset.AssetBytes,
                        FileName = asset.Name
                    });
                }
                else
                {
                    throw new NotSupportedException($"Unsupported file type: {asset.Name}");
                }

                // Tạo entity LessonAsset
                var lessonAsset = new Domain.Entities.LessonAsset
                {
                    LessonId = asset.LessonId,
                    //FileName = asset.Name,
                    AssetUrl = uploadAssetReponse.AssetUrl,
                    Width = uploadAssetReponse.Width,
                    Height = uploadAssetReponse.Height,
                    Duration = uploadAssetReponse.Duration,
                    Format = uploadAssetReponse.Format,
                    Size = uploadAssetReponse.Size,
                    Type = uploadAssetReponse.Type,
                    PublicId = uploadAssetReponse.PublicId,
                    CreatedAt = DateTime.UtcNow,
                    Name = asset.Name
                };

                assetsList.Add(lessonAsset);
            }

            await _unitOfWork.LessonAssets.AddRangeAsync(assetsList, cancellationToken);
            var result = await _unitOfWork.SaveChangesAsync(cancellationToken);

            return result > 0;
        }
    }
}
