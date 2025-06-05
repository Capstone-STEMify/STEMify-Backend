using MediatR;
using Shared.Protos.Resource;

namespace Resource.Application.Commands.Course
{
    public class UpdateCourseCommand : IRequest<Shared.Protos.Resource.Course>
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string ImageUrl { get; set; }
        public string Slug { get; set; }
        public string Description { get; set; }
        public int NumberOfSection { get; set; }
        public int Duration { get; set; }
        public CourseStatus Status { get; set; }
        public bool IsPublic { get; set; }
    }
}
