using Classroom.Application.Extensions.Mapping;
using Classroom.Application.Features.Classrooms.Queries.GetClassroomList;
using Classroom.Application.Models.ClassroomModels;
using Classroom.Application.Specifications.Classrooms;
using Contracts.Common.Interfaces;
using MediatR;
using Shared.SeedWork;

namespace Classroom.Application.Features.Classrooms.Queries.GetClassrooms
{
    public class GetClassroomListQueryHandler : IRequestHandler<GetClassroomListQuery, PagedList<ClassroomModel>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public GetClassroomListQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedList<ClassroomModel>> Handle(GetClassroomListQuery request, CancellationToken cancellationToken)
        {
            var classroomList = await _unitOfWork.Repository<Domain.Entities.Classroom, int>().GetEntitiesWithSpecAsync(new ClassroomSpecification(request.ClassroomParams));
            var totalItems = await _unitOfWork.Repository<Domain.Entities.Classroom, int>().CountAsync(new ClassroomSpecification(request.ClassroomParams));
            var result = classroomList.Any() ? classroomList.Select(x => x.ToClassroomModel()).ToList() : [];

            return new PagedList<ClassroomModel>(result, totalItems, request.ClassroomParams.PageNumber, request.ClassroomParams.PageSize);
        }
    }
}
