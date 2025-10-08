using Classroom.Application.Common.Interfaces;
using Classroom.Application.Extensions.Mapping;
using Classroom.Application.Models.EnrollmentModels;
using MediatR;

namespace Classroom.Application.Features.CourseEnrollments.Commands.UpdateCourseEnrollment
{
    public class UpdateCourseEnrollmentCommandHandler : IRequestHandler<UpdateCourseEnrollmentCommand, CourseEnrollmentModel>
    {
        private readonly IClassroomUnitOfWork _unitOfWork;
        public UpdateCourseEnrollmentCommandHandler(IClassroomUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }
        public async Task<CourseEnrollmentModel> Handle(UpdateCourseEnrollmentCommand request, CancellationToken cancellationToken)
        {
            var courseEnrollment = await _unitOfWork.CourseEnrollments
                                    .FindByIdAsync(request.Id, cancellationToken);
            if (courseEnrollment == null)
            {
                throw new KeyNotFoundException($"Course enrollment with ID {request.Id} not found.");
            }
            if (request.Status.HasValue)
            {
                courseEnrollment.Status = request.Status.Value;
            }
            await _unitOfWork.CourseEnrollments.UpdateAsync(courseEnrollment, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            var enrollmentModel = courseEnrollment.ToEnrollmentModel();

            return enrollmentModel;
        }
    }
}
