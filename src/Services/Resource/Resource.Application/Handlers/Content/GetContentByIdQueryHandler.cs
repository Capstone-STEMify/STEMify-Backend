using MediatR;
using Resource.Application.Common.Interfaces;
using Resource.Application.Queries.Content;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Content
{
    public class GetContentByIdQueryHandler : IRequestHandler<GetContentByIdQuery, ContentResponse>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public GetContentByIdQueryHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ContentResponse> Handle(
            GetContentByIdQuery request,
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
                    throw new KeyNotFoundException($"Content with ID {request.Id} not found.");

                var response = new ContentResponse
                {
                    Id = content.Id,
                    ContentName = content.ContentBody,
                    ContentType = (ContentType)content.ContentType,
                    FileName = content.FileName,
                    FileUrl = content.FileUrl,
                    UploadDate = content.UploadDate.HasValue
                        ? Google.Protobuf.WellKnownTypes.Timestamp.FromDateTimeOffset(
                            content.UploadDate.Value
                        )
                        : null,
                    Status = (ContentStatus)content.Status,
                    SectionId = content.SectionId,
                };

                return response;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while retrieving the content: {ex.Message}",
                    ex
                );
            }
        }
    }
}
