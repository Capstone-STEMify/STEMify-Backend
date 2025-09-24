using Contracts.Abstractions.Services;
using MediatR;
using Resource.Application.Commands.Content;
using Resource.Application.Common.Interfaces;
using Shared.DTOs.Cloudinary;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Content
{
    public class CreateContentCommandHandler
        : IRequestHandler<CreateContentCommand, ContentResponse>
    {
        private readonly IResourceUnitOfWork _unitOfWork;
        private readonly ICloudinaryService _cloudinaryService;

        public CreateContentCommandHandler(
            IResourceUnitOfWork unitOfWork,
            ICloudinaryService cloudinaryService
        )
        {
            _unitOfWork = unitOfWork;
            _cloudinaryService = cloudinaryService;
        }

        public async Task<ContentResponse> Handle(
            CreateContentCommand request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                string fileUrl = "";
                int duration = 0;
                if (request.ContentType == ContentType.Video)
                {
                    if (request.FileBytes != null && request.FileBytes.Length > 0)
                    {
                        var uploadRequest = new UploadVideoBytesRequest
                        {
                            FileBytes = request.FileBytes,
                            FileName = request.FileName,
                            ContentType = "video/mp4",
                        };
                        var video = await _cloudinaryService.UploadVideoAsync(uploadRequest);
                        fileUrl = video.AssetUrl;
                        duration = video.Duration ?? 0;
                    }
                }
                else if (request.ContentType == ContentType.Document)
                {
                    if (request.FileBytes != null && request.FileBytes.Length > 0)
                    {
                        var uploadRequest = new UploadDocumentBytesRequest
                        {
                            FileBytes = request.FileBytes,
                            FileName = request.FileName,
                            ContentType = "application/pdf",
                        };
                        fileUrl = (await _cloudinaryService.UploadDocumentAsync(uploadRequest)).AssetUrl;
                        duration = 3;
                    }
                }
                else if (request.ContentType == ContentType.Text)
                {
                    fileUrl = "";
                }

                var content = new Domain.Entities.Content
                {
                    Status = (Domain.Enums.ContentStatus)(int)request.Status,
                    ContentType = (Domain.Enums.ContentType)(int)request.ContentType,
                    ContentBody = request.ContentBody,
                    FileName = request.FileName ?? string.Empty,
                    FileUrl = fileUrl,
                    UploadDate = DateTimeOffset.UtcNow,
                    SectionId = request.SectionId,
                };

                await _unitOfWork.Contents.AddAsync(content, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                var response = new ContentResponse
                {
                    Id = content.Id,
                    ContentType = (ContentType)content.ContentType,
                    Status = (ContentStatus)content.Status,
                    ContentBody = content.ContentBody,
                    FileName = content.FileName,
                    FileUrl = content.FileUrl,
                    UploadDate = content.UploadDate.HasValue
                        ? Google.Protobuf.WellKnownTypes.Timestamp.FromDateTimeOffset(
                            content.UploadDate.Value
                        )
                        : null,
                    SectionId = content.SectionId,
                };

                return response;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while creating the content: {ex.Message}",
                    ex
                );
            }
        }
    }
}
