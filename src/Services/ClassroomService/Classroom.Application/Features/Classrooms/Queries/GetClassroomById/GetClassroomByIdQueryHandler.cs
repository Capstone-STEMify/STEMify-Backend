using Classroom.Application.Common.Interfaces;
using Classroom.Application.Extensions.Mapping;
using Classroom.Application.Models.ClassroomModels;
using Classroom.Application.Specifications.Classrooms;
using MediatR;
using Shared.Exceptions;

namespace Classroom.Application.Features.Classrooms.Queries.GetClassroomById
{
    public class GetClassroomByIdQueryHandler(IClassroomUnitOfWork unitOfWork)
        : IRequestHandler<GetClassroomByIdQuery, ClassroomModel>
    {
        private readonly IClassroomUnitOfWork _unitOfWork = unitOfWork;

        public async Task<ClassroomModel> Handle(
            GetClassroomByIdQuery request,
            CancellationToken cancellationToken
        )
        {
            var classroom = await _unitOfWork.Classrooms.FirstOrDefaultAsync(
                new ClassroomByIdSpecification(request.Id),
                cancellationToken
            );
            if (classroom == null)
            {
                throw new NotFoundException($"Classroom with ID {request.Id} not found.");
            }
            return classroom.ToClassroomModel();
        }
    }
}
