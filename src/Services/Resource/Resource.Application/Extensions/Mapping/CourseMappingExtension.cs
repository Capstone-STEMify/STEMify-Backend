using Contracts.Abstractions.Paging;
using Shared.Protos.Resource;

namespace Resource.Application.Extensions.Mapping
{
    public static class CourseMappingExtension
    {
        // Map Domain CourseResponse to gRPC CourseResponse
        public static Shared.Protos.Resource.CourseResponse ToGrpcCourseResponse(
            this Resource.Application.Models.Course.CourseResponse model
        )
        {
            var grpcCourse = new Shared.Protos.Resource.CourseResponse
            {
                Id = model.Id,
                Title = model.Title ?? string.Empty,
                ImageUrl = model.ImageUrl ?? string.Empty,
                Slug = model.Slug ?? string.Empty,
                Description = model.Description ?? string.Empty,
                NumberOfSection = model.NumberOfSection,
                Duration = model.Duration,
                Status = (Shared.Protos.Resource.CourseStatus)model.Status,
                DownloadCount = model.DownloadCount,
                IsPublic = model.IsPublic,
                CreatedByUserId = model.CreatedByUserId ?? string.Empty,
                AgeRangeId = model.AgeRangeId,
                CreatedDate = Google.Protobuf.WellKnownTypes.Timestamp.FromDateTimeOffset(
                    model.CreatedDate
                ),
                AgeRangeLabel = model.AgeRangeLabel ?? string.Empty,
            };

            if (model.LastModifiedDate != null)
                grpcCourse.LastModifiedDate =
                    Google.Protobuf.WellKnownTypes.Timestamp.FromDateTimeOffset(
                        model.LastModifiedDate.Value
                    );

            grpcCourse.CategoryNames.AddRange(model.CategoryNames ?? new List<string>());
            grpcCourse.SkillNames.AddRange(model.SkillNames ?? new List<string>());
            grpcCourse.StandardNames.AddRange(model.StandardNames ?? new List<string>());
            grpcCourse.LessonIds.AddRange(model.LessonIds ?? new List<int>());

            return grpcCourse;
        }

        // Map a page of Domain CourseResponse to gRPC PagedCourseList
        public static PagedCourseList ToGrpcPagedCourseList<T>(
            this IPageList<T> paged,
            Func<T, Shared.Protos.Resource.CourseResponse> mapper
        )
            where T : class
        {
            var response = new PagedCourseList
            {
                TotalCount = paged.TotalCount,
                PageNumber = paged.PageNumber,
                PageSize = paged.PageSize,
                TotalPages = paged.TotalPages,
            };

            response.Courses.AddRange(paged.Items.Select(mapper));
            return response;
        }
    }
}
