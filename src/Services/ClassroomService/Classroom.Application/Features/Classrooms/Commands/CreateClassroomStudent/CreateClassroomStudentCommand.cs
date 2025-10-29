using MediatR;
using Shared.Protos.Classroom;

namespace Classroom.Application.Features.Classrooms.Commands.CreateClassroomStudent
{
    public class CreateClassroomStudentCommand : IRequest<Unit>
    {
        public int ClassroomId { get; set; }
        public List<string> StudentIds { get; set; } = [];
    }
}
