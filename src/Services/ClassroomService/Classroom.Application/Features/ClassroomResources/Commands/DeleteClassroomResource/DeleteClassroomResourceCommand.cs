using MediatR;

namespace Classroom.Application.Features.ClassroomResources.Commands.DeleteClassroomResource
{
    public class DeleteClassroomResourceCommand : IRequest<bool>
    {
        public int ClassroomResourceId { get; set; }

        public DeleteClassroomResourceCommand(int classroomResourceId)
        {
            ClassroomResourceId = classroomResourceId;
        }
    }
}
