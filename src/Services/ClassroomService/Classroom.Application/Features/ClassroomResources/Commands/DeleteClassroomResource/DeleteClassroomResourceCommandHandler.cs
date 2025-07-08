using Classroom.Application.Common.Interfaces;
using MediatR;
using Shared.Exceptions;

namespace Classroom.Application.Features.ClassroomResources.Commands.DeleteClassroomResource
{
    public class DeleteClassroomResourceCommandHandler
        : IRequestHandler<DeleteClassroomResourceCommand, bool>
    {
        private readonly IClassroomUnitOfWork _unitOfWork;

        public DeleteClassroomResourceCommandHandler(IClassroomUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(
            DeleteClassroomResourceCommand request,
            CancellationToken cancellationToken
        )
        {
            var classroomResource = await _unitOfWork.ClassroomResources.FindByIdAsync(
                request.ClassroomResourceId,
                cancellationToken
            );
            if (classroomResource == null)
            {
                throw new NotFoundException(
                    $"Classroom resource with ID {request.ClassroomResourceId} not found."
                );
            }

            await _unitOfWork.ClassroomResources.DeleteAsync(classroomResource, cancellationToken);
            var result = await _unitOfWork.SaveChangesAsync(cancellationToken);
            return result > 0;
        }
    }
}
