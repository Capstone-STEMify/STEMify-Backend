using Business.Models.Lesson;
using Google.Protobuf;
using Infrastructure.Abstractions.Paging;
using Shared.Protos.Resource;

namespace Business.Extensions.Mapping
{
    public static class LessonMappingExtension
    {
        // Mapping from GRPC Response to Domain Model
        public static Models.Lesson.LessonResponse ToLessonResponse(
            this Shared.Protos.Resource.LessonResponse grpcLessonModel
        )
        {
            if (grpcLessonModel == null)
            {
                throw new ArgumentNullException(
                    nameof(grpcLessonModel),
                    "GRPC Lesson model cannot be null"
                );
            }
            return new Models.Lesson.LessonResponse
            {
                Id = grpcLessonModel.Id,
                Title = grpcLessonModel.Title,
                ImageUrl = grpcLessonModel.ImageUrl,
                Description = grpcLessonModel.Description,
                Duration = grpcLessonModel.Duration,
                OrderIndex = grpcLessonModel.OrderIndex,
                Status = grpcLessonModel.Status.ToString(),
                CourseId = grpcLessonModel.CourseId,
                CreatedByUserId = grpcLessonModel.CreatedByUserId,
                CreatedDate = grpcLessonModel.CreatedDate.ToDateTimeOffset(),
                LastModifiedDate = grpcLessonModel.LastModifiedDate.ToDateTimeOffset(),
                SectionIds = grpcLessonModel.SectionIds,
                AgeRangeLabel = grpcLessonModel.AgeRangeLabel,
                SkillNames = grpcLessonModel.SkillNames.ToList(),
                StandardNames = grpcLessonModel.StandardNames.ToList(),
                CategoryNames = grpcLessonModel.CategoryNames.ToList(),
            };
        }

        public static PageList<Models.Lesson.LessonResponse> ToPagedLessonResponse(
            this PagedLessonList grpcPagedLessonsResponse
        )
        {
            if (grpcPagedLessonsResponse == null)
            {
                throw new ArgumentNullException(
                    nameof(grpcPagedLessonsResponse),
                    "GRPC Paged Lessons response cannot be null"
                );
            }
            var items = grpcPagedLessonsResponse.Lessons.Select(c => c.ToLessonResponse()).ToList();
            return new PageList<Models.Lesson.LessonResponse>(
                items,
                grpcPagedLessonsResponse.PageNumber,
                grpcPagedLessonsResponse.PageSize,
                grpcPagedLessonsResponse.TotalCount
            );
        }

        // Mapping from Request Model to GRPC request

        public static async Task<CreateLessonRequest> ToCreateLessonRequest(
            this LessonCreateRequest lessonCreate
        )
        {
            if (lessonCreate == null)
            {
                throw new ArgumentNullException(
                    nameof(lessonCreate),
                    "Lesson create request cannot be null"
                );
            }

            ByteString imageValue = null;

            if (lessonCreate.Image != null && lessonCreate.Image.Length > 0)
            {
                using (var ms = new MemoryStream())
                {
                    await lessonCreate.Image.CopyToAsync(ms);
                    imageValue = ByteString.CopyFrom(ms.ToArray());
                }
            }

            return new CreateLessonRequest
            {
                Title = lessonCreate.Title,
                Image = imageValue,
                Description = lessonCreate.Description,
                CreatedByUserId = lessonCreate.CreatedByUserId,
                Duration = lessonCreate.Duration,
                OrderIndex = lessonCreate.OrderIndex,
                CourseId = lessonCreate.CourseId,
            };
        }

        public static QueryLessonsRequest ToGetLessonsRequest(this LessonParams lessonParams)
        {
            if (lessonParams == null)
            {
                throw new ArgumentNullException(
                    nameof(lessonParams),
                    "Lesson parameters cannot be null"
                );
            }
            return new QueryLessonsRequest
            {
                PageNumber = lessonParams.PageNumber,
                PageSize = lessonParams.PageSize,
                Search = lessonParams.Search ?? string.Empty,
                OrderBy = lessonParams.OrderBy?.ToLower() ?? string.Empty,
                CourseId = lessonParams.CourseId,
                CreatedByUserId = lessonParams.CreatedByUserId ?? string.Empty,
                Status = lessonParams.Status?.ToString() ?? string.Empty,
                Duration = lessonParams.Duration,
                AgeRangeId = lessonParams.AgeRangeId,
                CategoryId = lessonParams.CategoryId,
                SkillId = lessonParams.SkillId,
                StandardId = lessonParams.StandardId,
                SortDirection = lessonParams.SortDirection.ToString(),
            };
        }

        public static async Task<UpdateLessonRequest> ToUpdateLessonRequest(
            this LessonUpdateRequest lessonUpdate
        )
        {
            if (lessonUpdate == null)
            {
                throw new ArgumentNullException(
                    nameof(lessonUpdate),
                    "Lesson update request cannot be null"
                );
            }

            ByteString imageValue = null;

            if (lessonUpdate.Image != null && lessonUpdate.Image.Length > 0)
            {
                using (var ms = new MemoryStream())
                {
                    await lessonUpdate.Image.CopyToAsync(ms);
                    imageValue = ByteString.CopyFrom(ms.ToArray());
                }
            }

            return new UpdateLessonRequest
            {
                Title = lessonUpdate.Title,
                Image = imageValue,
                Description = lessonUpdate.Description,
                Duration = lessonUpdate.Duration,
                OrderIndex = lessonUpdate.OrderIndex,
                Status = (Shared.Protos.Resource.LessonStatus)lessonUpdate.Status,
            };
        }
    }
}
