using Classroom.Application.Common.Interfaces;
using Classroom.Application.Common.Interfaces.Cache;
using Classroom.Application.Extensions.Mapping;
using Classroom.Application.Models.ClassroomModels;
using Classroom.Application.Models.EnrollmentModels;
using Classroom.Domain.Entities;
using EventBus.Messages;
using MassTransit;
using MediatR;
using Shared.Enums;

namespace Classroom.Application.Features.CurriculumEnrollments.Commands.CreateCurriculumEnrollment
{
    public class CreateCurriculumEnrollmentCommandHandler
        : IRequestHandler<CreateCurriculumEnrollmentCommand, CurriculumEnrollmentModel>
    {
        private readonly IClassroomUnitOfWork _unitOfWork;
        private readonly IUserCacheService _userCache;
        private readonly ICurriculumCacheService _curriculumCache;
        private readonly IPublishEndpoint _publishEndpoint;
        private readonly ICourseCacheService _courseCache;

        public CreateCurriculumEnrollmentCommandHandler(
            IClassroomUnitOfWork unitOfWork,
            IUserCacheService userCache,
            IPublishEndpoint publishEndpoint,
            ICourseCacheService courseCache,
            ICurriculumCacheService curriculumCache)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _userCache = userCache ?? throw new ArgumentNullException(nameof(userCache));
            _curriculumCache = curriculumCache ?? throw new ArgumentNullException(nameof(curriculumCache));
            _publishEndpoint = publishEndpoint ?? throw new ArgumentNullException(nameof(publishEndpoint));
            _courseCache = courseCache ?? throw new ArgumentNullException(nameof(courseCache));
        }

        public async Task<CurriculumEnrollmentModel> Handle(
            CreateCurriculumEnrollmentCommand request,
            CancellationToken cancellationToken)
        {
            var student = await _userCache.GetByIdAsync(request.StudentId, cancellationToken)
                ?? throw new InvalidOperationException("Student not found.");

            var curriculum = await _curriculumCache.GetByIdAsync(request.CurriculumId, cancellationToken)
                ?? throw new InvalidOperationException("Curriculum not found.");

            var enrollment = await GetOrCreateCurriculumEnrollment(request, cancellationToken);

            await AutoEnrollFirstCourseAsync(request, student, curriculum, cancellationToken);

            await PublishCurriculumEnrollmentCreatedEventAsync(enrollment, student, curriculum, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return enrollment.ToEnrollmentModel(curriculum);
        }

        private async Task<CurriculumEnrollment> GetOrCreateCurriculumEnrollment(
            CreateCurriculumEnrollmentCommand request,
            CancellationToken cancellationToken)
        {
            var enrollment = request.ToEnrollmentEntity();
            var existing = await _unitOfWork.CurriculumEnrollments.FindOneAsync(
                e => e.StudentId == enrollment.StudentId && e.CurriculumId == enrollment.CurriculumId,
                cancellationToken);

            if (existing == null)
            {
                await _unitOfWork.CurriculumEnrollments.AddAsync(enrollment, cancellationToken);
                return enrollment;
            }

            if (existing.Status == EnrollmentStatus.Dropped)
            {
                existing.Status = EnrollmentStatus.InProgress;
                await _unitOfWork.CurriculumEnrollments.UpdateAsync(existing, cancellationToken);
                return existing;
            }

            throw new InvalidOperationException("The student is already enrolled in this course.");
        }

        private async Task AutoEnrollFirstCourseAsync(
            CreateCurriculumEnrollmentCommand request,
            UserModel student,
            CurriculumModel curriculum,
            CancellationToken cancellationToken)
        {
            var firstCourse = curriculum.Courses
                .OrderBy(c => c.OrderIndex)
                .FirstOrDefault();

            if (firstCourse == null)
                return;

            var existingCourseEnrollment = await _unitOfWork.CourseEnrollments.FindOneAsync(
                e => e.StudentId == request.StudentId && e.CourseId == firstCourse.Id,
                cancellationToken);

            if (existingCourseEnrollment == null)
            {
                var courseEnrollment = new CourseEnrollment
                {
                    StudentId = request.StudentId,
                    CourseId = firstCourse.Id,
                };

                await _unitOfWork.CourseEnrollments.AddAsync(courseEnrollment, cancellationToken);

                var course = await _courseCache.GetByIdAsync(firstCourse.Id, cancellationToken);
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

                await PublishCourseEnrollmentCreatedEventAsync(courseEnrollment, student, course, cancellationToken);
            }
            else if (existingCourseEnrollment.Status == EnrollmentStatus.Dropped)
            {
                existingCourseEnrollment.Status = EnrollmentStatus.InProgress;
                await _unitOfWork.CourseEnrollments.UpdateAsync(existingCourseEnrollment, cancellationToken);

                var course = await _courseCache.GetByIdAsync(firstCourse.Id, cancellationToken);
                await PublishCourseEnrollmentCreatedEventAsync(existingCourseEnrollment, student, course, cancellationToken);
            }
            else
            {
                throw new InvalidOperationException("The student is already enrolled in this course.");
            }
        }

        private async Task PublishCourseEnrollmentCreatedEventAsync(
            CourseEnrollment courseEnrollment,
            UserModel student,
            CourseModel course,
            CancellationToken cancellationToken)
        {
            var eventMessage = new CourseEnrollmentCreatedEvent
            {
                Id = courseEnrollment.Id,
                StudentId = courseEnrollment.StudentId.ToString(),
                StudentName = student?.Name ?? string.Empty,
                StudentEmail = student?.Email ?? string.Empty,
                CourseId = courseEnrollment.CourseId,
                CourseTitle = course.Title,
                EnrolledAt = courseEnrollment.EnrolledAt,
            };
            await _publishEndpoint.Publish(eventMessage, cancellationToken);
        }

        private async Task PublishCurriculumEnrollmentCreatedEventAsync(
            CurriculumEnrollment enrollment,
            UserModel student,
            CurriculumModel curriculum,
            CancellationToken cancellationToken)
        {
            var eventMessage = new CurriculumEnrollmentCreatedEvent
            {
                Id = enrollment.Id,
                StudentId = enrollment.StudentId.ToString(),
                StudentName = student?.Name ?? string.Empty,
                StudentEmail = student?.Email ?? string.Empty,
                CurriculumId = enrollment.CurriculumId,
                CurriculumTitle = curriculum.Title,
                EnrolledAt = enrollment.EnrolledAt,
            };
            await _publishEndpoint.Publish(eventMessage, cancellationToken);
        }
    }
}