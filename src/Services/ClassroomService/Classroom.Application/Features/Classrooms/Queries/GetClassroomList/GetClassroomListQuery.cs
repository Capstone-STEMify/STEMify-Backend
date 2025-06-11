using Classroom.Application.Models.ClassroomModels;
using Classroom.Application.Specifications.Classrooms;
using MediatR;
using Shared.SeedWork;

namespace Classroom.Application.Features.Classrooms.Queries.GetClassroomList
{
    public class GetClassroomListQuery(ClassroomParams classroomParams) : IRequest<PagedList<ClassroomModel>>
    {
        public ClassroomParams ClassroomParams { get; set; } = classroomParams;
    }
}
