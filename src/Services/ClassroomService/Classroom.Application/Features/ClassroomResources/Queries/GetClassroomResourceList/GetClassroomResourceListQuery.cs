using Classroom.Application.Models.ClassroomModels;
using Classroom.Application.Specifications.ClassroomResources;
using Infrastructure.Abstractions.Paging;
using MediatR;

namespace Classroom.Application.Features.ClassroomResources.Queries.GetClassroomResourceList
{
    public class GetClassroomResourceListQuery : IRequest<PageList<ClassroomResourceModel>>
    {
        public ClassroomResourceParams ClassroomResourceParams { get; set; }

        public GetClassroomResourceListQuery(ClassroomResourceParams classroomResourceParams)
        {
            ClassroomResourceParams =
                classroomResourceParams
                ?? throw new ArgumentNullException(nameof(classroomResourceParams));
        }
    }
}
