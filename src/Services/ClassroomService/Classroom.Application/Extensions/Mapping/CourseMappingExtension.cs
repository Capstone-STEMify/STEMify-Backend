using Classroom.Application.Models.ClassroomModels;
using Shared.Protos.Resource;

namespace Classroom.Application.Extensions.Mapping
{
    public static class CourseMappingExtension
    {
        public static CourseModel ToCourseModel(this CourseResponse response)
        {
            if (response == null)
            {
                throw new ArgumentNullException(nameof(response), "CourseResponse cannot be null");
            }
            return new CourseModel
            {
                Id = response.Id,
                Title = response.Title,
                Description = response.Description,
                ImageUrl = response.ImageUrl,
                Duration = response.Duration,
                AgeRangeLabel = response.AgeRangeLabel,
                //LessonIds = response.LessonIds.ToList()
            };
        }
    }
}
