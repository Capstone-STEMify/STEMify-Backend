using Classroom.Application.Models.ClassroomModels;
using MediatR;

namespace Classroom.Application.Queries.Classrooms
{
    public class GetClassroomByIdQuery(int id) : IRequest<ClassroomModel>
    {
        public int Id { get; } = id;
    }
}
