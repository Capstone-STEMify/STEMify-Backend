using Classroom.Application.Common.Interfaces;
using Classroom.Application.Common.Interfaces.Cache;
using Classroom.Application.Common.Interfaces.Grpc;
using Classroom.Application.Models.ClassroomModels;
using Classroom.Application.Models.EnrollmentModels;
using Classroom.Application.Models.ProgressModels;
using Classroom.Application.Specifications.StudentProgress;
using Classroom.Domain.Entities;
using Classroom.Domain.Enums;
using EventBus.Messages;
using MassTransit;
using MediatR;
using Shared.Enums;
using System.Security.Cryptography;
using System.Text;

namespace Classroom.Application.Features.StudentProgress.Commands.UpdateSectionProgress
{
    public class UpdateSectionProgressCommandHandler
        : IRequestHandler<UpdateSectionProgressCommand, StudentSectionProgressModel>
    {
        private readonly IClassroomUnitOfWork _unitOfWork;
        private readonly IPublishEndpoint _publishEndpoint;
        private readonly IGrpcLessonClient _grpcLessonClient;
        private readonly IGrpcCourseClient _grpcCourseClient;
        private readonly IUserCacheService _userCache;
        private readonly ICurriculumCacheService _curriculumCache;

        public UpdateSectionProgressCommandHandler(
            IClassroomUnitOfWork unitOfWork,
            IPublishEndpoint publishEndpoint,
            IGrpcLessonClient grpcLessonClient,
            IGrpcCourseClient grpcCourseClient,
            IUserCacheService userCache,
            ICurriculumCacheService curriculumCache
        )
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _publishEndpoint = publishEndpoint ?? throw new ArgumentNullException(nameof(publishEndpoint));
            _grpcLessonClient = grpcLessonClient ?? throw new ArgumentNullException(nameof(grpcLessonClient));
            _grpcCourseClient = grpcCourseClient ?? throw new ArgumentNullException(nameof(grpcCourseClient));
            _userCache = userCache ?? throw new ArgumentNullException(nameof(userCache));
            _curriculumCache = curriculumCache ?? throw new ArgumentNullException(nameof(curriculumCache));
        }

        public async Task<StudentSectionProgressModel> Handle(
            UpdateSectionProgressCommand request,
            CancellationToken cancellationToken
        )
        {
            var sectionProgress = await _unitOfWork.SectionProgress.FindOneAsync(
                sp =>
                    sp.LessonProgress.EnrollmentId == request.EnrollmentId
                    && sp.LessonProgress.LessonId == request.LessonId
                    && sp.SectionId == request.SectionId,
                cancellationToken
            );
            if (sectionProgress == null)
            {
                throw new InvalidOperationException("Section progress not found.");
            }

            sectionProgress.Status = ProgressStatus.Completed;
            sectionProgress.CompletedAt = DateTime.UtcNow;

            await _unitOfWork.SectionProgress.UpdateAsync(sectionProgress, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // If the section is completed, check if lesson and course are completed
            await UpdateLessonAndCourseProgress(
                sectionProgress.StudentLessonProgressId,
                cancellationToken
            );

            return new StudentSectionProgressModel
            {
                Id = sectionProgress.Id,
                SectionId = sectionProgress.SectionId,
                Status = sectionProgress.Status.ToString(),
                CompletedAt = sectionProgress.CompletedAt
            };
        }

        private async Task UpdateLessonAndCourseProgress(
            int lessonProgressId,
            CancellationToken cancellationToken
        )
        {
            var notCompletedSection = await _unitOfWork.SectionProgress.AnyAsync(
                sp =>
                    sp.StudentLessonProgressId == lessonProgressId
                    && sp.Status != ProgressStatus.Completed,
                cancellationToken
            );

            if (notCompletedSection)
                return;

            var lessonProgress = await _unitOfWork.LessonProgress.FindByIdAsync(
                lessonProgressId,
                cancellationToken
            );

            if (lessonProgress == null || lessonProgress.Status == ProgressStatus.Completed)
                return;

            lessonProgress.Status = ProgressStatus.Completed;
            lessonProgress.CompletedAt = DateTime.UtcNow;

            await _unitOfWork.LessonProgress.UpdateAsync(lessonProgress, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            var enrollment = await _unitOfWork.CourseEnrollments.FindByIdAsync(
                lessonProgress.EnrollmentId,
                cancellationToken
            );
            if (enrollment == null)
                return;
            var student = await _userCache.GetByIdAsync(enrollment.StudentId, cancellationToken);
            var lesson = await _grpcLessonClient.GetLessonByIdAsync(lessonProgress.LessonId);

            var course = await _grpcCourseClient.GetCourseByIdAsync(enrollment.CourseId);
            int totalLessons = course.LessonIds?.Count ?? 0;
            if (totalLessons > 0)
            {
                // Count completed lessons for this enrollment
                var spec = new StudentCompletedLessonProgressByEnrollmentSpec(enrollment.Id);
                var completedLessons = await _unitOfWork.LessonProgress.CountAsync(
                    spec,
                    cancellationToken
                );
                enrollment.ProgressPercentage = (int)Math.Round((completedLessons * 100.0) / totalLessons);
            }
            else
            {
                enrollment.ProgressPercentage = 0;
            }

            await _unitOfWork.CourseEnrollments.UpdateAsync(enrollment, cancellationToken);

            await _publishEndpoint.Publish(
                new LessonCompletedEvent
                {
                    Id = lessonProgress.Id,
                    StudentId = enrollment.StudentId.ToString(),
                    StudentName = student?.Name ?? "Unknown Student",
                    StudentEmail = student?.Email ?? string.Empty,
                    Status = lessonProgress.Status.ToString(),
                    LessonId = lessonProgress.LessonId,
                    LessonName = lesson.Title,
                    CompletedAt = lessonProgress.CompletedAt ?? DateTime.UtcNow,
                },
                cancellationToken
            );

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var notCompletedLesson = await _unitOfWork.LessonProgress.AnyAsync(
                lp =>
                    lp.EnrollmentId == lessonProgress.EnrollmentId
                    && lp.Status != ProgressStatus.Completed,
                cancellationToken
            );

            if (notCompletedLesson)
                return;

            enrollment.Status = EnrollmentStatus.Completed;
            enrollment.CompletedAt = DateTime.UtcNow;

            await _unitOfWork.CourseEnrollments.UpdateAsync(enrollment, cancellationToken);

            await _publishEndpoint.Publish(
                new CourseCompletedEvent
                {
                    Id = enrollment.Id,
                    StudentId = enrollment.StudentId.ToString(),
                    StudentName = student?.Name ?? "Unknown Student",
                    StudentEmail = student?.Email ?? string.Empty,
                    CourseId = enrollment.CourseId,
                    CourseTitle = course.Title,
                    CompletedAt = enrollment.CompletedAt ?? DateTime.UtcNow,
                },
                cancellationToken
            );

            await CreateCourseCertificateAsync(enrollment, student, course, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            await CheckAndCreateCurriculumCertificateAsync(enrollment, student, cancellationToken);
        }

        private async Task CreateCourseCertificateAsync(
            CourseEnrollment enrollment,
            UserModel student,
            CourseModel course,
            CancellationToken cancellationToken)
        {
            var existingCertificate = await _unitOfWork.Certificates.FindOneAsync(
                c => c.CourseEnrollmentId == enrollment.Id && c.CertificateType == CertificateType.Course,
                cancellationToken
            );
            if (existingCertificate != null)
                return;

            var certificate = new Certificate
            {
                UserId = enrollment.StudentId,
                CourseEnrollmentId = enrollment.Id,
                CertificateType = CertificateType.Course,
                IssueDate = DateTime.UtcNow,
                VerificationCode = GenerateVerificationCode(CertificateType.Course, student.UserId, course.Code ?? "COURSE", DateTime.UtcNow),
                Title = course.Title,
                UserName = student?.Name ?? student?.Email ?? "Unknown Student",
                CertificateUrl = ""
            };

            await _unitOfWork.Certificates.AddAsync(certificate, cancellationToken);
        }

        private async Task CheckAndCreateCurriculumCertificateAsync(
            CourseEnrollment enrollment,
            UserModel student,
            CancellationToken cancellationToken)
        {
            // Find all curriculum enrollments for this user that are in progress
            var curriculumEnrollments = await _unitOfWork.CurriculumEnrollments.FindAsync(
                ce => ce.StudentId == enrollment.StudentId && ce.Status == EnrollmentStatus.InProgress,
                cancellationToken
            );

            foreach (var curriculumEnrollment in curriculumEnrollments)
            {
                // Get curriculum details (including all courses) from cache
                var curriculum = await _curriculumCache.GetByIdAsync(curriculumEnrollment.CurriculumId, cancellationToken);
                if (curriculum == null || curriculum.Courses == null || curriculum.Courses.Count == 0)
                    continue;

                int totalCourses = curriculum.Courses.Count;
                int completedCourses = 0;

                foreach (var course in curriculum.Courses)
                {
                    var courseEnrollment = await _unitOfWork.CourseEnrollments.FindOneAsync(
                        ce => ce.StudentId == curriculumEnrollment.StudentId
                            && ce.CourseId == course.Id
                            && ce.Status == EnrollmentStatus.Completed,
                        cancellationToken
                    );
                    if (courseEnrollment != null)
                    {
                        completedCourses++;
                    }
                }

                curriculumEnrollment.ProgressPercentage = totalCourses > 0
                    ? (int)Math.Round((completedCourses * 100.0) / totalCourses)
                    : 0;

                await _unitOfWork.CurriculumEnrollments.UpdateAsync(curriculumEnrollment, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                bool allCoursesCompleted = totalCourses > 0 && completedCourses == totalCourses;

                if (allCoursesCompleted)
                {
                    // Check if curriculum certificate already exists
                    var existingCertificate = await _unitOfWork.Certificates.FindOneAsync(
                        c => c.CurriculumEnrollmentId == curriculumEnrollment.Id && c.CertificateType == CertificateType.Curriculum,
                        cancellationToken
                    );
                    if (existingCertificate != null)
                        continue;

                    curriculumEnrollment.Status = EnrollmentStatus.Completed;
                    curriculumEnrollment.CompletedAt = DateTime.UtcNow;

                    await _unitOfWork.CurriculumEnrollments.UpdateAsync(curriculumEnrollment, cancellationToken);

                    await _publishEndpoint.Publish(
                        new CurricullumCompletedEvent
                        {
                            Id = curriculumEnrollment.Id,
                            StudentId = enrollment.StudentId.ToString(),
                            StudentName = student?.Name ?? "Unknown Student",
                            StudentEmail = student?.Email ?? string.Empty,
                            CurriculumId = curriculumEnrollment.CurriculumId,
                            CurriculumTitle = curriculum.Title,
                            CompletedAt = enrollment.CompletedAt ?? DateTime.UtcNow,
                        },
                        cancellationToken
                    );

                    var certificate = new Certificate
                    {
                        UserId = curriculumEnrollment.StudentId,
                        CurriculumEnrollmentId = curriculumEnrollment.Id,
                        CertificateType = CertificateType.Curriculum,
                        IssueDate = DateTime.UtcNow,
                        UserName = student?.Name ?? student?.Email ?? "Unknown Student",
                        Title = curriculum.Title,
                        VerificationCode = GenerateVerificationCode(CertificateType.Curriculum, student.UserId, curriculum.Code ?? "CURR", DateTime.UtcNow),
                        CertificateUrl = ""
                    };

                    await _unitOfWork.Certificates.AddAsync(certificate, cancellationToken);
                    await _unitOfWork.SaveChangesAsync(cancellationToken);
                }
            }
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