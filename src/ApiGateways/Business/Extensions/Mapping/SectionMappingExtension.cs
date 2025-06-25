using Business.Models.Section;
using Infrastructure.Abstractions.Paging;
using Shared.Protos.Resource;

namespace Business.Extensions.Mapping
{
    public static class SectionMappingExtension
    {
        // Mapping from GRPC Response to Domain Model
        public static Models.Section.SectionResponse ToSectionResponse(
            this Shared.Protos.Resource.SectionResponse grpcSectionModel
        )
        {
            if (grpcSectionModel == null)
            {
                throw new ArgumentNullException(
                    nameof(grpcSectionModel),
                    "GRPC Section model cannot be null"
                );
            }
            return new Models.Section.SectionResponse
            {
                Id = grpcSectionModel.Id,
                Description = grpcSectionModel.Description,
                Duration = grpcSectionModel.Duration,
                OrderIndex = grpcSectionModel.OrderIndex,
                Status = grpcSectionModel.Status.ToString(),
                LessonId = grpcSectionModel.LessonId,

                QuizIds = grpcSectionModel.QuizIds,
                ContentIds = grpcSectionModel.ContentIds,
            };
        }

        public static PageList<Models.Section.SectionResponse> ToPagedSectionResponse(
            this PagedSectionList grpcPagedSectionsResponse
        )
        {
            if (grpcPagedSectionsResponse == null)
            {
                throw new ArgumentNullException(
                    nameof(grpcPagedSectionsResponse),
                    "GRPC Paged Sections response cannot be null"
                );
            }
            var items = grpcPagedSectionsResponse
                .Sections.Select(c => c.ToSectionResponse())
                .ToList();
            return new PageList<Models.Section.SectionResponse>(
                items,
                grpcPagedSectionsResponse.PageNumber,
                grpcPagedSectionsResponse.PageSize,
                grpcPagedSectionsResponse.TotalCount
            );
        }

        // Mapping from Request Model to GRPC request

        public static CreateSectionRequest ToCreateSectionRequest(
            this SectionCreateRequest sectionCreate
        )
        {
            if (sectionCreate == null)
            {
                throw new ArgumentNullException(
                    nameof(sectionCreate),
                    "Section create request cannot be null"
                );
            }
            return new CreateSectionRequest
            {
                Description = sectionCreate.Description,
                Duration = sectionCreate.Duration,
                OrderIndex = sectionCreate.OrderIndex,
                LessonId = sectionCreate.LessonId,
            };
        }

        public static QuerySectionsRequest ToGetSectionsRequest(this SectionParams sectionParams)
        {
            if (sectionParams == null)
            {
                throw new ArgumentNullException(
                    nameof(sectionParams),
                    "Section parameters cannot be null"
                );
            }
            return new QuerySectionsRequest
            {
                PageNumber = sectionParams.PageNumber,
                PageSize = sectionParams.PageSize,
                Search = sectionParams.Search ?? string.Empty,
                OrderBy = sectionParams.OrderBy?.ToLower() ?? string.Empty,
                LessonId = sectionParams.LessonId,
                Status = sectionParams.Status?.ToString() ?? string.Empty,
            };
        }

        public static UpdateSectionRequest ToUpdateSectionRequest(
            this SectionUpdateRequest sectionUpdate
        )
        {
            if (sectionUpdate == null)
            {
                throw new ArgumentNullException(
                    nameof(sectionUpdate),
                    "Section update request cannot be null"
                );
            }
            return new UpdateSectionRequest
            {
                Description = sectionUpdate.Description,
                Duration = sectionUpdate.Duration,
                OrderIndex = sectionUpdate.OrderIndex,
                Status = (Shared.Protos.Resource.SectionStatus)sectionUpdate.Status,
            };
        }
    }
}
