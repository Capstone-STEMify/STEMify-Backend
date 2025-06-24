using Shared.Protos.Classroom;

namespace Business.Models.ClassroomResource
{
    public class ClassroomResourceResponse
    {
        public int Id { get; set; }
        public int ClassroomId { get; set; }
        public Course Course { get; set; }
    }

    public class Course
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public string Description { get; set; } = string.Empty;
        public int Duration { get; set; } = 0;
        public string AgeRangeLabel { get; set; } = string.Empty;

        public static explicit operator Course(GrpcCourseModel v)
        {
            throw new NotImplementedException();
        }
    }
}
