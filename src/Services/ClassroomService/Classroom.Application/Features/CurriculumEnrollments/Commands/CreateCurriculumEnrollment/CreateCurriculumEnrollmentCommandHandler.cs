using Classroom.Application.Common.Interfaces;
using Classroom.Application.Common.Interfaces.Cache;
using Classroom.Application.Extensions.Mapping;
using Classroom.Application.Models.ClassroomModels;
using Classroom.Application.Models.EnrollmentModels;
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

                var enrollment = await GetOrCreateCurriculumEnrollment(request, cancellationToken);

                await AutoEnrollFirstCourseAsync(request, student, curriculum, enrollment, cancellationToken);

                await PublishCurriculumEnrollmentCreatedEventAsync(enrollment, student, curriculum, cancellationToken);

                await _unitOfWork.SaveChangesAsync(cancellationToken);

                return enrollment.ToEnrollmentModel(curriculum);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to create curriculum enrollment.", ex);
            }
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
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                return enrollment;
            }

            if (existing.Status == EnrollmentStatus.Dropped)
            {
                existing.Status = EnrollmentStatus.InProgress;
                await _unitOfWork.CurriculumEnrollments.UpdateAsync(existing, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                return existing;
            }

            throw new InvalidOperationException("The student is already enrolled in this course.");
        }

        private async Task AutoEnrollFirstCourseAsync(
            CreateCurriculumEnrollmentCommand request,
            UserModel student,
            CurriculumModel curriculum,
            CurriculumEnrollment enrollment,
            CancellationToken cancellationToken)
        {
            // Order courses by OrderIndex
            var orderedCourses = curriculum.Courses.OrderBy(c => c.OrderIndex).ToList();

            // Track the next course to enroll if not all are complete
            CourseDetail? nextCourseToEnroll = null;
            bool allCoursesCompleted = true;

            foreach (var courseDetail in orderedCourses)
            {
                var courseEnrollment = await _unitOfWork.CourseEnrollments.FindOneAsync(
                    e => e.StudentId == request.StudentId && e.CourseId == courseDetail.Id,
                    cancellationToken);

                // If this is the least order index course, and it's InProgress, do nothing
                if (courseDetail == orderedCourses.First())
                {
                    if (courseEnrollment != null && courseEnrollment.Status == EnrollmentStatus.InProgress)
                    {
                        return;
                    }
                }

                bool isCompleted = courseEnrollment != null
                    && courseEnrollment.Status != EnrollmentStatus.Dropped
                    // && courseEnrollment.Certificate != null
                ;

                if (!isCompleted)
                {
                    allCoursesCompleted = false;
                    nextCourseToEnroll = courseDetail;
                    break; // Enroll only the next incomplete course
                }
            }

            if (allCoursesCompleted)
            {
                // Create a curriculum certificate if not already exists
                var existingCertificate = await _unitOfWork.Certificates.FindOneAsync(
                    c => c.UserId == request.StudentId && c.CurriculumEnrollmentId == enrollment.Id,
                    cancellationToken);

                if (existingCertificate == null)
                {
                    var certificate = new Certificate
                    {
                        UserId = request.StudentId,
                        CurriculumEnrollmentId = enrollment.Id,
                        CertificateType = Domain.Enums.CertificateType.Curriculum,
                        VerificationCode = GenerateVerificationCode(CertificateType.Curriculum, student.UserId, curriculum.Code ?? "CURR", DateTime.UtcNow),
                        CertificateUrl = ""
                    };
                    await _unitOfWork.Certificates.AddAsync(certificate, cancellationToken);

                    enrollment.Status = EnrollmentStatus.Completed;
                    enrollment.CompletedAt = DateTime.UtcNow;
                    await _unitOfWork.CurriculumEnrollments.UpdateAsync(enrollment);
                }
                return;
            }

            // Enroll in the next incomplete course
            if (nextCourseToEnroll != null)
            {
                var existingCourseEnrollment = await _unitOfWork.CourseEnrollments.FindOneAsync(
                    e => e.StudentId == request.StudentId && e.CourseId == nextCourseToEnroll.Id,
                    cancellationToken);

                if (existingCourseEnrollment == null)
                {
                    var courseEnrollment = new CourseEnrollment
                    {
                        StudentId = request.StudentId,
                        CourseId = nextCourseToEnroll.Id,
                    };

                    await _unitOfWork.CourseEnrollments.AddAsync(courseEnrollment, cancellationToken);
                    await _unitOfWork.SaveChangesAsync(cancellationToken);

                    var course = await _courseCache.GetByIdAsync(nextCourseToEnroll.Id, cancellationToken);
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

                    var course = await _courseCache.GetByIdAsync(nextCourseToEnroll.Id, cancellationToken);
                    await PublishCourseEnrollmentCreatedEventAsync(existingCourseEnrollment, student, course, cancellationToken);
                }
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