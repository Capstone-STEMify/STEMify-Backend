using Classroom.Application.Common.Interfaces;
using Classroom.Application.Common.Interfaces.Cache;
using Classroom.Application.Extensions.Mapping;
using Classroom.Application.Models.EnrollmentModels;
using Classroom.Application.Specifications.CourseEnrollments;
using Classroom.Domain.Entities;
using Classroom.Domain.Enums;
using EventBus.Messages;
using MassTransit;
using MediatR;
using Shared.Enums;

namespace Classroom.Application.Features.CourseEnrollments.Commands.CreateCourseEnrollment
{
    public class CreateCourseEnrollmentCommandHandler
        : IRequestHandler<CreateCourseEnrollmentCommand, CourseEnrollmentModel>
    {
        private readonly IClassroomUnitOfWork _unitOfWork;
        private readonly IUserCacheService _userCache;
        private readonly ICourseCacheService _courseCache;
        private readonly IPublishEndpoint _publishEndpoint;

        public CreateCourseEnrollmentCommandHandler(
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

            var courseEnrollment = request.ToEnrollmentEntity();
            var spec = new GetLatestActiveCourseEnrollmentSpecification
                            (request.StudentId, request.CourseId);
            var existingCourseEnrollment = await _unitOfWork.CourseEnrollments
                .FirstOrDefaultAsync(spec, cancellationToken);

            if (existingCourseEnrollment == null)
            {
                courseEnrollment.Status = EnrollmentStatus.NotStarted;
                await _unitOfWork.CourseEnrollments.AddAsync(courseEnrollment, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                // Add lesson progress since this is a new courseEnrollment
                foreach (var lessonId in course.LessonIds)
                {
                    var lessonProgress = new StudentLessonProgress
                    {
                        EnrollmentId = courseEnrollment.Id,
                        LessonId = lessonId,
                        Status = ProgressStatus.NotStarted,
                    };
                    await _unitOfWork.LessonProgress.AddAsync(lessonProgress, cancellationToken);
                }
            }
            //else if (existingCourseEnrollment.Status == EnrollmentStatus.Dropped)
            //{
            //    existingCourseEnrollment.Status = EnrollmentStatus.InProgress;
            //    await _unitOfWork.CourseEnrollments.UpdateAsync(existingCourseEnrollment, cancellationToken);
            //    courseEnrollment = existingCourseEnrollment;
            //}
            // Prevent duplicate courseEnrollment
            else
            {
                throw new InvalidOperationException(
                    $"The student is already enrolled in this course."
                );
            }

            // Publish events to queue
            var enrollmentCreated = new CourseEnrollmentCreatedEvent
            {
                Id = courseEnrollment.Id,
                StudentId = courseEnrollment.StudentId.ToString(),
                StudentName = student?.Name ?? string.Empty,
                StudentEmail = student?.Email ?? string.Empty,
                CourseId = courseEnrollment.CourseId,
                CourseTitle = course.Title,
                EnrolledAt = courseEnrollment.EnrolledAt,
            };
            await _publishEndpoint.Publish(enrollmentCreated);

            // Save all changes
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var enrollmentModel = courseEnrollment.ToEnrollmentModel(course);

            return enrollmentModel;
        }
    }
}
