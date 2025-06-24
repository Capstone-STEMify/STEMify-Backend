using Classroom.Application.Models.ClassroomModels;
using MediatR;

namespace Classroom.Application.Features.Resources.Commands.CreateResource
{
    public class CreateClassroomResourceCommand : IRequest<ClassroomResourceModel>
    {
        public int ClassroomId { get; set; }
        public int CourseId { get; set; }
    }
}
