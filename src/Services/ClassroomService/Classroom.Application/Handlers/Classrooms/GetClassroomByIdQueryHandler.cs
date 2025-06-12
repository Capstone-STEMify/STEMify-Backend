//using Classroom.Application.Common.Interfaces;
//using Classroom.Application.Extensions.Mapping;
//using Classroom.Application.Models.ClassroomModels;
//using Classroom.Application.Queries.Classrooms;
//using MediatR;
//using Shared.Exceptions;

//namespace Classroom.Application.Handlers.Classrooms
//{
//    public class GetClassroomByIdQueryHandler : IRequestHandler<GetClassroomByIdQuery, ClassroomModel>
//    {
//        private readonly IClassroomUnitOfWork _unitOfWork;
//        public GetClassroomByIdQueryHandler(IClassroomUnitOfWork unitOfWork)
//        {
//            _unitOfWork = unitOfWork;
//        }
//        public async Task<ClassroomModel> Handle(GetClassroomByIdQuery request, CancellationToken cancellationToken)
//        {
//            var classroom = await _unitOfWork.Classrooms.GetEntityWithSpecAsync(new ClassroomSpecification(request.Id));
//            if (classroom == null)
//            {
//                throw new NotFoundException("Classroom not found");
//            }
//            return classroom.ToClassroomModel();
//        }
//    }
//}
