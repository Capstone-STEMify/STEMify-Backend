using Business.Models.Content;
using Google.Protobuf;
using Infrastructure.Abstractions.Paging;
using Shared.Protos.Resource;

namespace Business.Extensions.Mapping
{
    public static class ContentMappingExtension
    {
        // Mapping from GRPC Response to Domain Model
        public static Models.Content.ContentResponse ToContentResponse(
            this Shared.Protos.Resource.ContentResponse grpcContentModel
        )
        {
            if (grpcContentModel == null)
            {
                throw new ArgumentNullException(
                    nameof(grpcContentModel),
                    "GRPC Content model cannot be null"
                );
            }
            return new Models.Content.ContentResponse
            {
                Id = grpcContentModel.Id,
                ContentType = grpcContentModel.ContentType.ToString(),
                ContentName = grpcContentModel.ContentName,
                FileName = grpcContentModel.FileName,
                FileUrl = grpcContentModel.FileUrl,
                UploadDate = grpcContentModel.UploadDate.ToDateTimeOffset(),
                SectionId = grpcContentModel.SectionId,
                Status = grpcContentModel.Status.ToString(),
            };
        }

        public static PageList<Models.Content.ContentResponse> ToPagedContentResponse(
            this PagedContentList grpcPagedContentsResponse
        )
        {
            if (grpcPagedContentsResponse == null)
            {
                throw new ArgumentNullException(
                    nameof(grpcPagedContentsResponse),
                    "GRPC Paged Contents response cannot be null"
                );
            }
            var items = grpcPagedContentsResponse
                .Contents.Select(c => c.ToContentResponse())
                .ToList();
            return new PageList<Models.Content.ContentResponse>(
                items,
                grpcPagedContentsResponse.PageNumber,
                grpcPagedContentsResponse.PageSize,
                grpcPagedContentsResponse.TotalCount
            );
        }

        // Mapping from Request Model to GRPC request

        public static async Task<CreateContentRequest> ToCreateContentRequest(
            this ContentCreateRequest contentCreate
        )
        {
            if (contentCreate == null)
            {
                throw new ArgumentNullException(
                    nameof(contentCreate),
                    "Content create request cannot be null"
                );
            }

            ByteString fileValue = null;

            if (contentCreate.File != null && contentCreate.File.Length > 0)
            {
                using (var ms = new MemoryStream())
                {
                    await contentCreate.File.CopyToAsync(ms);
                    fileValue = ByteString.CopyFrom(ms.ToArray());
                }
            }

            return new CreateContentRequest
            {
                ContentType = (Shared.Protos.Resource.ContentType)contentCreate.ContentType,
                ContentName = contentCreate.ContentName,
                FileName = contentCreate.File == null ? "" : contentCreate.File.FileName,
                File = fileValue,
                SectionId = contentCreate.SectionId,
            };
        }

        public static QueryContentsRequest ToGetContentsRequest(this ContentParams contentParams)
        {
            if (contentParams == null)
            {
                throw new ArgumentNullException(
                    nameof(contentParams),
                    "Content parameters cannot be null"
                );
            }
            return new QueryContentsRequest
            {
                PageNumber = contentParams.PageNumber,
                PageSize = contentParams.PageSize,
                Search = contentParams.Search ?? string.Empty,
                OrderBy = contentParams.OrderBy?.ToLower() ?? string.Empty,
                Status = contentParams.Status?.ToString() ?? string.Empty,
                ContentType = contentParams.ContentType?.ToString() ?? string.Empty,
                SectionId = contentParams.SectionId,
            };
        }

        public static async Task<UpdateContentRequest> ToUpdateContentRequest(
            this ContentUpdateRequest contentUpdate
        )
        {
            if (contentUpdate == null)
            {
                throw new ArgumentNullException(
                    nameof(contentUpdate),
                    "Content update request cannot be null"
                );
            }

            ByteString fileValue = null;

            if (contentUpdate.File != null && contentUpdate.File.Length > 0)
            {
                using (var ms = new MemoryStream())
                {
                    await contentUpdate.File.CopyToAsync(ms);
                    fileValue = ByteString.CopyFrom(ms.ToArray());
                }
            }

            return new UpdateContentRequest
            {
                ContentType = (Shared.Protos.Resource.ContentType)contentUpdate.ContentType,
                ContentName = contentUpdate.ContentName,
                FileName = contentUpdate.File == null ? "" : contentUpdate.File.FileName,
                File = fileValue,
                Status = (Shared.Protos.Resource.ContentStatus)contentUpdate.Status,
            };
        }
    }
}
