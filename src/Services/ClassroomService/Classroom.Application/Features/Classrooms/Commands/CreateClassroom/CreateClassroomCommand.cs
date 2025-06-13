using Classroom.Application.Models.ClassroomModels;
using MediatR;
namespace Classroom.Application.Features.Classrooms.Commands.CreateClassroom
{
    public class CreateClassroomCommand(CreateClassroomModel createClassroomModel) : IRequest<ClassroomModel>
    {
        public CreateClassroomModel CreateClassroomModel { get; } = createClassroomModel;
    }
}
