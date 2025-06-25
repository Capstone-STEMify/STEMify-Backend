using MediatR;
using Resource.Application.Commands.Content;
using Resource.Application.Common.Interfaces;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Content
{
    public class CreateContentCommandHandler
        : IRequestHandler<CreateContentCommand, ContentResponse>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public CreateContentCommandHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ContentResponse> Handle(
            CreateContentCommand request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var content = new Domain.Entities.Content
                {
                    Status = (Domain.Enums.ContentStatus)(int)request.Status,
                    ContentType = (Domain.Enums.ContentType)(int)request.ContentType,
                    ContentName = request.ContentName,
                    FileName = request.FileName,
                    FileUrl = request.FileUrl,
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
                    ContentName = content.ContentName,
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
