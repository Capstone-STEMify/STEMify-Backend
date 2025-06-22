using Classroom.Application.Common.Interfaces;
using Classroom.Application.Extensions.Mapping;
using Classroom.Application.Models.ClassroomModels;
using Classroom.Application.Specifications.ClassroomResources;
using Infrastructure.Abstractions.Paging;
using MediatR;

namespace Classroom.Application.Features.ClassroomResources.Queries.GetClassroomResourceList
{
    public class GetClassroomResourceListQueryHandler : IRequestHandler<GetClassroomResourceListQuery, PageList<ClassroomResourceModel>>
    {
        private readonly IClassroomUnitOfWork _unitOfWork;

        public GetClassroomResourceListQueryHandler(IClassroomUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }
        public async Task<PageList<ClassroomResourceModel>> Handle(GetClassroomResourceListQuery request, CancellationToken cancellationToken)
        {
            var param = request.ClassroomResourceParams;
            var spec = new ClassroomResourceByClassroomIdSpecification(param);

            var classroomResources = await _unitOfWork.ClassroomResources.GetAllAsync(spec, cancellationToken);
            var totalCount = await _unitOfWork.ClassroomResources.CountAsync(spec, cancellationToken);
            var result = new PageList<ClassroomResourceModel>(
                classroomResources.Select(x => x.ToClassroomResourceModel()).ToList(),
                param.PageNumber,
                param.PageSize,
                totalCount
            );
            return result;
        }
    }
}
