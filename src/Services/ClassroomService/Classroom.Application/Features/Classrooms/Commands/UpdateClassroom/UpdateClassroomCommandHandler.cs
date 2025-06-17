using Classroom.Application.Common.Interfaces;
using Classroom.Application.Extensions.Mapping;
using Classroom.Application.Models.ClassroomModels;
using Classroom.Application.Specifications.Classrooms;
using MediatR;
using Shared.Exceptions;

namespace Classroom.Application.Features.Classrooms.Commands.UpdateClassroom
{
    public class UpdateClassroomCommandHandler
        : IRequestHandler<UpdateClassroomCommand, ClassroomModel>
    {
        private readonly IClassroomUnitOfWork _unitOfWork;

        public UpdateClassroomCommandHandler(IClassroomUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ClassroomModel> Handle(
            UpdateClassroomCommand request,
            CancellationToken cancellationToken
        )
        {
            var classroomEntity = await _unitOfWork.Classrooms.FirstOrDefaultAsync(
                new ClassroomByIdSpecification(request.Id),
                cancellationToken
            );
            if (classroomEntity == null)
            {
                throw new NotFoundException($"Classroom with ID {request.Id} not found.");
            }

            classroomEntity.PatchFromCommand(request);
            await _unitOfWork.Classrooms.UpdateAsync(classroomEntity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return classroomEntity.ToClassroomModel();
        }
    }
}
