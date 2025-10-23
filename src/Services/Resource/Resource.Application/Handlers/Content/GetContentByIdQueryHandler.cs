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
            var content = await _unitOfWork.Contents.FindByIdAsync(
                request.Id,
                cancellationToken
            );

            if (content == null)
                throw new KeyNotFoundException($"Content with ID {request.Id} not found.");

            var response = new ContentResponse
            {
                Id = content.Id,
                ContentBody = content.ContentBody,
                ContentType = content.ContentType.ToString(),
                FileName = content.FileName,
                FileUrl = content.FileUrl,
                UploadDate = content.UploadDate.HasValue
                    ? Google.Protobuf.WellKnownTypes.Timestamp.FromDateTimeOffset(
                        content.UploadDate.Value
                    )
                    : null,
                Status = content.Status.ToString(),
                SectionId = content.SectionId,
            };

            return response;
        }
    }
}
