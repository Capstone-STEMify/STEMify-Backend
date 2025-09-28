using Classroom.Application.Common.Interfaces;
using Classroom.Application.Common.Interfaces.Cache;
using Classroom.Application.Extensions.Mapping;
using Classroom.Application.Features.CourseEnrollments.Commands.CreateCourseEnrollment;
using Classroom.Application.Models.EnrollmentModels;
using Classroom.Domain.Entities;
using EventBus.Messages;
using MassTransit;
using MediatR;
using Shared.Enums;

namespace Classroom.Application.Features.Enrollments.Commands.CreateEnrollment
{
    public class CreateEnrollmentCommandHandler
        : IRequestHandler<CreateCourseEnrollmentCommand, CourseEnrollmentModel>
    {
        private readonly IClassroomUnitOfWork _unitOfWork;
        private readonly IUserCacheService _userCache;
        private readonly ICourseCacheService _courseCache;
        private readonly IPublishEndpoint _publishEndpoint;

        public CreateEnrollmentCommandHandler(
            IClassroomUnitOfWork unitOfWork,
            IUserCacheService userCache,
            IPublishEndpoint publishEndpoint,
            ICourseCacheService courseCache
        )
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _userCache = userCache ?? throw new ArgumentNullException(nameof(userCache));
            _courseCache = courseCache ?? throw new ArgumentNullException(nameof(courseCache));
            _publishEndpoint =
                publishEndpoint ?? throw new ArgumentNullException(nameof(publishEndpoint));
        }

        public async Task<CourseEnrollmentModel> Handle(
            CreateCourseEnrollmentCommand request,
            CancellationToken cancellationToken
        )
        {
            // Validate the student exists
            var student = await _userCache.GetByIdAsync(request.StudentId, cancellationToken);
            // Validate the course exists
            var course = await _courseCache.GetByIdAsync(request.CourseId, cancellationToken);

            var enrollment = request.ToEnrollmentEntity();
            var existingEnrollment = await _unitOfWork.CourseEnrollments.FindOneAsync(
                e => e.StudentId == enrollment.StudentId && e.CourseId == enrollment.CourseId,
                cancellationToken
            );

            if (existingEnrollment == null)
            {
                await _unitOfWork.CourseEnrollments.AddAsync(enrollment, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                // Add lesson progress since this is a new enrollment
                foreach (var lessonId in course.LessonIds)
                {
                    var lessonProgress = new StudentLessonProgress
                    {
                        EnrollmentId = enrollment.Id,
                        LessonId = lessonId,
                        Status = ProgressStatus.NotStarted,
                    };
                    await _unitOfWork.LessonProgress.AddAsync(lessonProgress, cancellationToken);
                }
            }
            else if (existingEnrollment.Status == EnrollmentStatus.Dropped)
            {
                existingEnrollment.Status = EnrollmentStatus.InProgress;
                await _unitOfWork.CourseEnrollments.UpdateAsync(existingEnrollment, cancellationToken);
                enrollment = existingEnrollment;
            }
            // Prevent duplicate enrollment
            else
            {
                throw new InvalidOperationException(
                    $"The student is already enrolled in this course."
                );
            }

            // Publish events to queue
            var enrollmentCreated = new CourseEnrollmentCreatedEvent
            {
                Id = enrollment.Id,
                StudentId = enrollment.StudentId.ToString(),
                StudentName = student?.Name ?? string.Empty,
                StudentEmail = student?.Email ?? string.Empty,
                CourseId = enrollment.CourseId,
                CourseTitle = course.Title,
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
