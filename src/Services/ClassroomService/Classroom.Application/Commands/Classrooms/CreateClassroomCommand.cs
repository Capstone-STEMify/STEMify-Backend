using Classroom.Application.Models.ClassroomModels;
using MediatR;
namespace Classroom.Application.Commands.Classrooms
{
    public class CreateClassroomCommand(CreateClassroomModel createClassroomModel) : IRequest<ClassroomModel>
    {
        public CreateClassroomModel CreateClassroomModel { get; } = createClassroomModel;
    }
}
