using Classroom.Application.Common.Interfaces;
using Classroom.Domain.Enums;
using MediatR;
using Shared.Enums;
using Shared.Exceptions;

namespace Classroom.Application.Features.Enrollments.Commands.DeleteEnrollment
{
    public class DeleteEnrollmentCommandHandler : IRequestHandler<DeleteEnrollmentCommand, bool>
    {
        private readonly IClassroomUnitOfWork _unitOfWork;

        public DeleteEnrollmentCommandHandler(IClassroomUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(
            DeleteEnrollmentCommand request,
            CancellationToken cancellationToken
        )
        {
            var enrollment = await _unitOfWork.CourseEnrollments.FindByIdAsync(
                request.EnrollmentId,
                cancellationToken
            );
            if (enrollment == null)
            {
                throw new NotFoundException(
                    $"Enrollment with ID {request.EnrollmentId} not found."
                );
            }

            enrollment.Status = EnrollmentStatus.Dropped;
            await _unitOfWork.CourseEnrollments.UpdateAsync(enrollment, cancellationToken);
            var result = await _unitOfWork.SaveChangesAsync(cancellationToken);
            return result > 0;
        }
    }
}
