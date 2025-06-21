using Shared.Protos.Resource;

namespace Classroom.Application.Extensions.Mapping
{
    public static class CourseMappingExtension
    {
        public static Domain.Entities.Course ToCourseEntity (this CourseResponse response)
        {
            if (response == null)
            {
                throw new ArgumentNullException(nameof(response), "CourseResponse cannot be null");
            }
            return new Domain.Entities.Course
            {
                Id = response.Id,
                Title = response.Title,
                Description = response.Description,
                ImageUrl = response.ImageUrl,
                Status = (Shared.Enums.CourseStatus) response.Status,
                Slug = response.Slug,
                Duration = response.Duration,
                //AgeRangeLabel = response.AgeRangeLabel,
            };
        }
    }
}
