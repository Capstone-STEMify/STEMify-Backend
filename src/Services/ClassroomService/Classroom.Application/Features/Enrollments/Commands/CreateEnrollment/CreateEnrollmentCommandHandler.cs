using Classroom.Application.Common.Interfaces;
using Classroom.Application.Extensions.Mapping;
using Classroom.Application.Models.EnrollmentModels;
using Classroom.Application.Specifications.Enrollments;
using Classroom.Domain.Enums;
using MediatR;

namespace Classroom.Application.Features.Enrollments.Commands.CreateEnrollment
{
    public class CreateEnrollmentCommandHandler
        : IRequestHandler<CreateEnrollmentCommand, EnrollmentModel>
    {
        private readonly IClassroomUnitOfWork _unitOfWork;

        public CreateEnrollmentCommandHandler(IClassroomUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }

        public async Task<EnrollmentModel> Handle(
            CreateEnrollmentCommand request,
            CancellationToken cancellationToken
        )
        {
            var enrollment = request.ToEnrollmentEntity();
            var existingEnrollment = await _unitOfWork.Enrollments.FindOneAsync(
                e => e.StudentId == enrollment.StudentId && e.ClassroomId == enrollment.ClassroomId,
                cancellationToken
            );

            if (existingEnrollment == null)
            {
                await _unitOfWork.Enrollments.AddAsync(enrollment, cancellationToken);
            }
            else if (existingEnrollment.Status == EnrollmentStatus.Withdrawn)
            {
                existingEnrollment.Status = EnrollmentStatus.Active;
                await _unitOfWork.Enrollments.UpdateAsync(existingEnrollment, cancellationToken);
                enrollment = existingEnrollment;
            }
            // Prevent duplicate enrollment
            else
            {
                throw new InvalidOperationException(
                    $"The student is already enrolled in this class."
                );
            }

            // TODO: Publish events to queue if any

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var result = await _unitOfWork.Enrollments.FirstOrDefaultAsync(
                new EnrollmentByIdSpecification(enrollment.Id),
                cancellationToken
            );
            return result?.ToEnrollmentModel()
                ?? throw new InvalidOperationException("Failed to retrieve the saved enrollment.");
            ;
        }
    }
}
