using Classroom.Application.Common.Interfaces;
using Classroom.Application.Common.Interfaces.Cache;
using Classroom.Application.Extensions.Mapping;
using Classroom.Application.Models.ClassroomModels;
using Classroom.Application.Models.EnrollmentModels;
using Classroom.Application.Specifications.CourseEnrollments;
using Classroom.Application.Specifications.CurriculumEnrollments;
using Classroom.Domain.Entities;
using Classroom.Domain.Enums;
using EventBus.Messages;
using MassTransit;
using MediatR;
using Shared.Enums;
using System.Security.Cryptography;
using System.Text;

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
            try
            {

                var student = await _userCache.GetByIdAsync(request.StudentId, cancellationToken)
                    ?? throw new InvalidOperationException("Student not found.");

                var curriculum = await _curriculumCache.GetByIdAsync(request.CurriculumId, cancellationToken)
                    ?? throw new InvalidOperationException("Curriculum not found.");

                var enrollment = await CreateCurriculumEnrollment(request, cancellationToken);

                await AutoEnrollCourseAsync(request, student, curriculum, enrollment, cancellationToken);

                await PublishCurriculumEnrollmentCreatedEventAsync(enrollment, student, curriculum, cancellationToken);

                await _unitOfWork.SaveChangesAsync(cancellationToken);

                return enrollment.ToEnrollmentModel(curriculum);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to create curriculum enrollment.", ex);
            }
        }

        private async Task<CurriculumEnrollment> CreateCurriculumEnrollment(
            CreateCurriculumEnrollmentCommand request,
            CancellationToken cancellationToken)
        {
            var enrollment = request.ToEnrollmentEntity();
            var spec = new GetLatestActiveCurriculumEnrollmentSpecification
                (enrollment.StudentId, enrollment.CurriculumId);
            var existing = await _unitOfWork.CurriculumEnrollments
                .FirstOrDefaultAsync(spec, cancellationToken);

            if (existing == null)
            {
                enrollment.Status = EnrollmentStatus.NotStarted;
                await _unitOfWork.CurriculumEnrollments.AddAsync(enrollment, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                return enrollment;
            }

            throw new InvalidOperationException("The student is already enrolled in this curriculum.");
        }

        private async Task AutoEnrollCourseAsync(
            CreateCurriculumEnrollmentCommand request,
            UserModel student,
            CurriculumModel curriculum,
            CurriculumEnrollment enrollment,
            CancellationToken cancellationToken)
        {
            var orderedCourses = curriculum.Courses.OrderBy(c => c.OrderIndex).ToList();

            if (enrollment.Status == EnrollmentStatus.NotStarted)
            {
                await EnrollAllCoursesAsNotStartedAsync(request.StudentId, orderedCourses, cancellationToken);
            }
            else if (enrollment.Status == EnrollmentStatus.InProgress)
            {
                var firstCourse = orderedCourses.FirstOrDefault();
                if (firstCourse != null)
                {
                    await EnrollFirstCourseAsInProgressAsync(request.StudentId, student, firstCourse, cancellationToken);
                }
            }
        }

        private async Task EnrollAllCoursesAsNotStartedAsync(
            Guid studentId,
            List<CourseDetail> orderedCourses,
            CancellationToken cancellationToken)
        {
            foreach (var courseDetail in orderedCourses)
            {
                var spec = new GetLatestActiveCourseEnrollmentSpecification
                            (studentId, courseDetail.Id);
                var existing = await _unitOfWork.CourseEnrollments
                    .FirstOrDefaultAsync(spec, cancellationToken);

                if (existing == null)
                {
                    var courseEnrollment = new CourseEnrollment
                    {
                        StudentId = studentId,
                        CourseId = courseDetail.Id,
                        Status = EnrollmentStatus.NotStarted
                    };

                    await _unitOfWork.CourseEnrollments.AddAsync(courseEnrollment, cancellationToken);
                    await _unitOfWork.SaveChangesAsync(cancellationToken);
                    await CreateLessonProgressAsync(courseEnrollment, courseDetail.Id, cancellationToken);
                }
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        private async Task EnrollFirstCourseAsInProgressAsync(
            Guid studentId,
            UserModel student,
            CourseDetail firstCourse,
            CancellationToken cancellationToken)
        {
            var existing = await _unitOfWork.CourseEnrollments.FindOneAsync(
                e => e.StudentId == studentId && e.CourseId == firstCourse.Id,
                cancellationToken);

            if (existing == null || existing.Status == EnrollmentStatus.Dropped)
            {
                var courseEnrollment = new CourseEnrollment
                {
                    StudentId = studentId,
                    CourseId = firstCourse.Id,
                    Status = EnrollmentStatus.InProgress
                };

                await _unitOfWork.CourseEnrollments.AddAsync(courseEnrollment, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                await CreateLessonProgressAsync(courseEnrollment, firstCourse.Id, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                var course = await _courseCache.GetByIdAsync(firstCourse.Id, cancellationToken);
                await PublishCourseEnrollmentCreatedEventAsync(courseEnrollment, student, course, cancellationToken);
            }
        }

        private async Task CreateLessonProgressAsync(
            CourseEnrollment courseEnrollment,
            int courseId,
            CancellationToken cancellationToken)
        {
            var course = await _courseCache.GetByIdAsync(courseId, cancellationToken);

            foreach (var lessonId in course.LessonIds)
            {
                var lessonProgress = new StudentLessonProgress
                {
                    EnrollmentId = courseEnrollment.Id,
                    LessonId = lessonId,
                    Status = ProgressStatus.NotStarted
                };

                await _unitOfWork.LessonProgress.AddAsync(lessonProgress, cancellationToken);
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

        private string GenerateVerificationCode(
            CertificateType type,
            string userId,
            string code,
            DateTime issuedAt)
        {
            const string base62 = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";

            // Combine inputs into a unique string
            var raw = $"{type}-{userId}-{issuedAt:yyyyMMddHHmmss}-{code}";

            using var sha = SHA256.Create();
            var hashBytes = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));

            // Take first 8 bytes (64 bits)
            ulong value = BitConverter.ToUInt64(hashBytes, 0);

            // Convert to Base62
            var sb = new StringBuilder();
            while (value > 0)
            {
                sb.Insert(0, base62[(int)(value % 62)]);
                value /= 62;
            }

            var prefix = type switch
            {
                CertificateType.Course => "C",
                CertificateType.Curriculum => "CR",
                _ => "X"
            };

            return $"{prefix}-{sb.ToString().PadLeft(12, '0')}";
        }
    }
}