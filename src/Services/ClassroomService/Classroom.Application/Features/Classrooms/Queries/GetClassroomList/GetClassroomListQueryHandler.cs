using Classroom.Application.Common.Interfaces;
using Classroom.Application.Extensions.Mapping;
using Classroom.Application.Models.ClassroomModels;
using Classroom.Application.Queries.Classrooms;
using Classroom.Application.Specifications.Classrooms;
using Infrastructure.Abstractions.Paging;
using MediatR;

namespace Classroom.Application.Features.Classrooms.Queries.GetClassroomList
{
    public class GetClassroomListQueryHandler(IClassroomUnitOfWork unitOfWork)
        : IRequestHandler<GetClassroomListQuery, PageList<ClassroomModel>>
    {
        private readonly IClassroomUnitOfWork _unitOfWork = unitOfWork;

        public async Task<PageList<ClassroomModel>> Handle(
            GetClassroomListQuery request,
            CancellationToken cancellationToken
        )
        {
            var param = request.ClassroomParams;
            var spec = new ClassroomSpecification(param);

            var classrooms = await _unitOfWork.Classrooms.GetAllAsync(spec, cancellationToken);
            var totalCount = await _unitOfWork.Classrooms.CountAsync(spec, cancellationToken);
            var result = new PageList<ClassroomModel>(
                classrooms.Select(x => x.ToClassroomModel()).ToList(),
                param.PageNumber,
                param.PageSize,
                totalCount
            );
            return result;
        }
    }
}
