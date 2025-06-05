using MediatR;

namespace Resource.Application.Commands.Course
{
    public class DeleteCourseCommand : IRequest
    {
        public int Id { get; set; }
    }
}
