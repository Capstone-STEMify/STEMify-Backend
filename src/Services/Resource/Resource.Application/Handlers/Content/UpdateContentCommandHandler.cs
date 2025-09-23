using Contracts.Abstractions.Services;
using MediatR;
using Resource.Application.Commands.Content;
using Resource.Application.Common.Interfaces;
using Shared.DTOs.Cloudinary;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Content
{
    public class UpdateContentCommandHandler
        : IRequestHandler<UpdateContentCommand, ContentResponse>
    {
        private readonly IResourceUnitOfWork _unitOfWork;
        private readonly ICloudinaryService _cloudinaryService;

        public UpdateContentCommandHandler(
            IResourceUnitOfWork unitOfWork,
            ICloudinaryService cloudinaryService
        )
        {
            _unitOfWork = unitOfWork;
            _cloudinaryService = cloudinaryService;
        }

        public async Task<ContentResponse> Handle(
            UpdateContentCommand request,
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
                            FileName = request.FileName ?? "Video",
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
                            FileName = request.FileName ?? "Document",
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

                var content = await _unitOfWork.Contents.FindByIdAsync(
                    request.Id,
                    cancellationToken
                );
                if (content == null)
                    return null;

                content.Status = (Domain.Enums.ContentStatus)(int)request.Status;
                content.ContentType = (Domain.Enums.ContentType)(int)request.ContentType;
                if (!string.IsNullOrEmpty(request.ContentName))
                    content.ContentBody = request.ContentName;
                if (!string.IsNullOrEmpty(request.FileName))
                    content.FileName = request.FileName ?? string.Empty;
                content.FileUrl = fileUrl;

                await _unitOfWork.Contents.UpdateAsync(content, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                var response = new ContentResponse
                {
                    Id = content.Id,
                    Status = (ContentStatus)content.Status,
                    ContentBody = content.ContentBody,
                    ContentType = (ContentType)content.ContentType,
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
                    $"An error occurred while updating the content: {ex.Message}",
                    ex
                );
            }
        }
    }
}
