using Business.Models.Course;
using Google.Protobuf;
using Google.Protobuf.WellKnownTypes;
using Infrastructure.Abstractions.Paging;
using Shared.Protos.Resource;

namespace Business.Extensions.Mapping
{
    public static class CourseMappingExtension
    {
        // Mapping from GRPC Response to Domain Model
        public static Models.Course.CourseResponse ToCourseResponse(
            this Shared.Protos.Resource.CourseResponse grpcCourseModel
        )
        {
            if (grpcCourseModel == null)
            {
                throw new ArgumentNullException(
                    nameof(grpcCourseModel),
                    "GRPC Course model cannot be null"
                );
            }
            return new Models.Course.CourseResponse
            {
                Id = grpcCourseModel.Id,
                Title = grpcCourseModel.Title,
                ImageUrl = grpcCourseModel.ImageUrl,
                Slug = grpcCourseModel.Slug,
                Description = grpcCourseModel.Description,
                NumberOfSection = grpcCourseModel.NumberOfSection,
                Duration = grpcCourseModel.Duration,
                Status = grpcCourseModel.Status.ToString(),
                DownloadCount = grpcCourseModel.DownloadCount,
                IsPublic = grpcCourseModel.IsPublic,
                CreatedByUserId = grpcCourseModel.CreatedByUserId,
                AgeRangeId = grpcCourseModel.AgeRangeId,
                CreatedDate = grpcCourseModel.CreatedDate.ToDateTimeOffset(),
                LastModifiedDate = grpcCourseModel.LastModifiedDate.ToDateTimeOffset(),
                AgeRangeLabel = grpcCourseModel.AgeRangeLabel,
                CategoryNames = grpcCourseModel.CategoryNames.ToList(),
                SkillNames = grpcCourseModel.SkillNames.ToList(),
                StandardNames = grpcCourseModel.StandardNames.ToList(),
                LessonIds = grpcCourseModel.LessonIds.ToList(),
            };
        }

        public static PageList<Models.Course.CourseResponse> ToPagedCourseResponse(
            this PagedCourseList grpcPagedCoursesResponse
        )
        {
            if (grpcPagedCoursesResponse == null)
            {
                throw new ArgumentNullException(
                    nameof(grpcPagedCoursesResponse),
                    "GRPC Paged Courses response cannot be null"
                );
            }
            var items = grpcPagedCoursesResponse.Courses.Select(c => c.ToCourseResponse()).ToList();
            return new PageList<Models.Course.CourseResponse>(
                items,
                grpcPagedCoursesResponse.PageNumber,
                grpcPagedCoursesResponse.PageSize,
                grpcPagedCoursesResponse.TotalCount
            );
        }

        // Mapping from Request Model to GRPC request

        public static async Task<CreateCourseRequest> ToCreateCourseRequest(
            this CourseCreateRequest courseCreate
        )
        {
            if (courseCreate == null)
                throw new ArgumentNullException(
                    nameof(courseCreate),
                    "Course create request cannot be null"
                );

            ByteString imageValue = null;

            if (courseCreate.Image != null && courseCreate.Image.Length > 0)
            {
                using (var ms = new MemoryStream())
                {
                    await courseCreate.Image.CopyToAsync(ms);
                    imageValue = ByteString.CopyFrom(ms.ToArray());
                }
            }

            // Map all properties to the gRPC CreateCourseRequest
            return new CreateCourseRequest
            {
                Title = courseCreate.Title,
                Image = imageValue,
                Slug = courseCreate.Slug,
                Description = courseCreate.Description,
                CreatedByUserId = courseCreate.CreatedByUserId,
                AgeRangeId = courseCreate.AgeRangeId,
                SkillIds = { courseCreate.SkillIds },
                CategoryIds = { courseCreate.CategoryIds },
                StandardIds = { courseCreate.StandardIds },
            };
        }

        public static QueryCoursesRequest ToGetCoursesRequest(this CourseParams courseParams)
        {
            if (courseParams == null)
            {
                throw new ArgumentNullException(
                    nameof(courseParams),
                    "Course parameters cannot be null"
                );
            }
            return new QueryCoursesRequest
            {
                PageNumber = courseParams.PageNumber,
                PageSize = courseParams.PageSize,
                Search = courseParams.Search ?? string.Empty,
                OrderBy = courseParams.OrderBy?.ToLower() ?? string.Empty,
                IsPublic = courseParams.IsPublic,
                CreatedByUserId = courseParams.CreatedByUserId ?? string.Empty,
                Status = courseParams.Status?.ToString() ?? string.Empty,
                AgeRangeId = courseParams.AgeRangeId,
                Duration = courseParams.Duration,
                CategoryId = courseParams.CategoryId,
                SkillId = courseParams.SkillId,
                StandardId = courseParams.StandardId,
                SortDirection = courseParams.SortDirection.ToString(),
            };
        }

        public static async Task<UpdateCourseRequest> ToUpdateCourseRequest(
            this CourseUpdateRequest courseUpdate
        )
        {
            if (courseUpdate == null)
            {
                throw new ArgumentNullException(
                    nameof(courseUpdate),
                    "Course update request cannot be null"
                );
            }

            ByteString imageValue = null;

            if (courseUpdate.Image != null && courseUpdate.Image.Length > 0)
            {
                using (var ms = new MemoryStream())
                {
                    await courseUpdate.Image.CopyToAsync(ms);
                    imageValue = ByteString.CopyFrom(ms.ToArray());
                }
            }
            var grpcUpdateCourseRequest = new UpdateCourseRequest
            {
                Title = courseUpdate.Title,
                Image = imageValue,
                Slug = courseUpdate.Slug,
                Description = courseUpdate.Description,
                AgeRangeId = courseUpdate.AgeRangeId,
                CategoryIds = { courseUpdate.CategoryIds },
                SkillIds = { courseUpdate.SkillIds },
                StandardIds = { courseUpdate.StandardIds },
            };
            if (courseUpdate.Status.HasValue)
            {
                grpcUpdateCourseRequest.Status = (CourseStatus)courseUpdate.Status.Value;
            }
            return grpcUpdateCourseRequest;
        }
    }
}
