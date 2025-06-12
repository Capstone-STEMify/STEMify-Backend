using Classroom.Application.Extensions.Mapping;
using Classroom.Application.Models.ClassroomModels;
using Classroom.Application.Queries.Classrooms;
using Classroom.Application.Specifications.Classrooms;
using Contracts.Abstractions.Persistence;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Shared.Exceptions;

namespace Classroom.Application.Handlers.Classrooms
{
    public class GetClassroomByIdQueryHandler : IRequestHandler<GetClassroomByIdQuery, ClassroomModel>
    {
        private readonly IUnitOfWork _unitOfWork;
        public GetClassroomByIdQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<ClassroomModel> Handle(GetClassroomByIdQuery request, CancellationToken cancellationToken)
        {
            var classroom = await _unitOfWork.Repository<Domain.Entities.Classroom, int>().GetEntityWithSpecAsync(new ClassroomSpecification(request.Id));
            if (classroom == null)
            {
                throw new NotFoundException("Classroom not found");
            }
            return classroom.ToClassroomModel();
        }
    }
}
