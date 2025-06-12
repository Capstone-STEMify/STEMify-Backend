//using Classroom.Application.Extensions.Mapping;
//using Classroom.Application.Models.ClassroomModels;
//using Classroom.Application.Queries.Classrooms;
//using Classroom.Application.Specifications.Classrooms;
//using Contracts.Abstractions.Persistence;
//using MediatR;
//using Infrastructure.Abstractions.Paging;

//namespace Classroom.Application.Handlers.Classrooms
//{
//    public class GetClassroomListQueryHandler : IRequestHandler<GetClassroomListQuery, PageList<ClassroomModel>>
//    {
//        private readonly IUnitOfWork _unitOfWork;
//        public GetClassroomListQueryHandler(IUnitOfWork unitOfWork)
//        {
//            _unitOfWork = unitOfWork;
//        }

//        public async Task<PageList<ClassroomModel>> Handle(GetClassroomListQuery request, CancellationToken cancellationToken)
//        {
//            var classroomList = await _unitOfWork.Repository<Domain.Entities.Classroom, int>().GetEntitiesWithSpecAsync(new ClassroomSpecification(request.ClassroomParams));
//            var totalItems = await _unitOfWork.Repository<Domain.Entities.Classroom, int>().CountAsync(new ClassroomSpecification(request.ClassroomParams));
//            var result = classroomList.Any() ? classroomList.Select(x => x.ToClassroomModel()).ToList() : [];

//            return new PageList<ClassroomModel>(result, totalItems, request.ClassroomParams.PageNumber, request.ClassroomParams.PageSize);
//        }
//    }
//}
