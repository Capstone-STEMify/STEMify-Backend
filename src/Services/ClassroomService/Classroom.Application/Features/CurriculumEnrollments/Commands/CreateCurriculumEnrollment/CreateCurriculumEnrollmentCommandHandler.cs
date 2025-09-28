using Classroom.Application.Common.Interfaces;
using Classroom.Application.Common.Interfaces.Cache;
using Classroom.Application.Extensions.Mapping;
using Classroom.Application.Models.EnrollmentModels;
using Classroom.Domain.Entities;
using EventBus.Messages;
using MassTransit;
using MediatR;
using Shared.Enums;
using Shared.Protos.Classroom;

namespace Classroom.Application.Features.CurriculumEnrollments.Commands.CreateCurriculumEnrollment
{
    public class CreateCurriculumEnrollmentCommandHandler
        : IRequestHandler<CreateCurriculumEnrollmentCommand, CurriculumEnrollmentModel>
    {
        private readonly IClassroomUnitOfWork _unitOfWork;
        private readonly IUserCacheService _userCache;
        private readonly ICurriculumCacheService _courseCache;
        private readonly IPublishEndpoint _publishEndpoint;

        public CreateCurriculumEnrollmentCommandHandler(
            IClassroomUnitOfWork unitOfWork,
            IUserCacheService userCache,
            IPublishEndpoint publishEndpoint,
            ICurriculumCacheService courseCache
        )
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _userCache = userCache ?? throw new ArgumentNullException(nameof(userCache));
            _courseCache = courseCache ?? throw new ArgumentNullException(nameof(courseCache));
            _publishEndpoint =
                publishEndpoint ?? throw new ArgumentNullException(nameof(publishEndpoint));
        }

        public async Task<CurriculumEnrollmentModel> Handle(
            CreateCurriculumEnrollmentCommand request,
            CancellationToken cancellationToken
        )
        {
            // Validate the student exists
            var student = await _userCache.GetByIdAsync(request.StudentId, cancellationToken);
            // Validate the course exists
            var course = await _courseCache.GetByIdAsync(request.CurriculumId, cancellationToken);

            var enrollment = request.ToEnrollmentEntity();
            var existingCurriculumEnrollment = await _unitOfWork.CurriculumEnrollments.FindOneAsync(
                e => e.StudentId == enrollment.StudentId && e.CurriculumId == enrollment.CurriculumId,
                cancellationToken
            );

            if (existingCurriculumEnrollment == null)
            {
                await _unitOfWork.CurriculumEnrollments.AddAsync(enrollment, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            else if (existingCurriculumEnrollment.Status == EnrollmentStatus.Dropped)
            {
                existingCurriculumEnrollment.Status = EnrollmentStatus.InProgress;
                await _unitOfWork.CurriculumEnrollments.UpdateAsync(existingCurriculumEnrollment, cancellationToken);
                enrollment = existingCurriculumEnrollment;
            }
            // Prevent duplicate enrollment
            else
            {
                throw new InvalidOperationException(
                    $"The student is already enrolled in this course."
                );
            }

            // Publish events to queue
            var enrollmentCreated = new CurriculumEnrollmentCreatedEvent
            {
                Id = enrollment.Id,
                StudentId = enrollment.StudentId.ToString(),
                StudentName = student?.Name ?? string.Empty,
                StudentEmail = student?.Email ?? string.Empty,
                CurriculumId = enrollment.CurriculumId,
                CurriculumTitle = course.Title,
                EnrolledAt = enrollment.EnrolledAt,
            };
            await _publishEndpoint.Publish(enrollmentCreated);

            // Save all changes
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var enrollmentModel = enrollment.ToEnrollmentModel(course);

            return enrollmentModel;
        }
    }
}
