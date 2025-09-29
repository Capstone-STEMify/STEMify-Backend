using Classroom.Application.Common.Interfaces;
using Classroom.Application.Features.CurriculumEnrollments.Commands.DeleteCurriculumEnrollment;
using Classroom.Domain.Enums;
using MediatR;
using Shared.Enums;
using Shared.Exceptions;

namespace Classroom.Application.Features.Enrollments.Commands.DeleteEnrollment
{
    public class DeleteEnrollmentCommandHandler : IRequestHandler<DeleteCurriculumEnrollmentCommand, bool>
    {
        private readonly IClassroomUnitOfWork _unitOfWork;

        public DeleteEnrollmentCommandHandler(IClassroomUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(
            DeleteCurriculumEnrollmentCommand request,
            CancellationToken cancellationToken
        )
        {
            var enrollment = await _unitOfWork.CurriculumEnrollments.FindByIdAsync(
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
            await _unitOfWork.CurriculumEnrollments.UpdateAsync(enrollment, cancellationToken);
            var result = await _unitOfWork.SaveChangesAsync(cancellationToken);
            return result > 0;
        }
    }
}
