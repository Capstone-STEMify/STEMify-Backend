using MediatR;
using Resource.Application.Commands.Content;
using Resource.Application.Common.Interfaces;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Content
{
    public class UpdateContentCommandHandler
        : IRequestHandler<UpdateContentCommand, ContentResponse>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public UpdateContentCommandHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ContentResponse> Handle(
            UpdateContentCommand request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var content = await _unitOfWork.Contents.FindByIdAsync(
                    request.Id,
                    cancellationToken
                );
                if (content == null)
                    return null;

                content.Status = (Domain.Enums.ContentStatus)(int)request.Status;
                content.ContentType = (Domain.Enums.ContentType)(int)request.ContentType;
                content.ContentName = request.ContentName;
                content.FileName = request.FileName;
                content.FileUrl = request.FileUrl;

                await _unitOfWork.Contents.UpdateAsync(content, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                var response = new ContentResponse
                {
                    Id = content.Id,
                    Status = (ContentStatus)content.Status,
                    ContentName = content.ContentName,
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
