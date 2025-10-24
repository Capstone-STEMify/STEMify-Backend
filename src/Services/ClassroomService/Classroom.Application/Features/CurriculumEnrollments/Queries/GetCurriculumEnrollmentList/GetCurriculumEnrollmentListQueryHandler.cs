using Classroom.Application.Common.Interfaces;
using Classroom.Application.Common.Interfaces.Cache;
using Classroom.Application.Models.ClassroomModels;
using Classroom.Application.Models.EnrollmentModels;
using Classroom.Domain.Entities;
using Infrastructure.Abstractions.Paging;
using Infrastructure.Common.Paging;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Classroom.Application.Features.CurriculumEnrollments.Queries.GetCurriculumEnrollmentList
{
    public class GetCurriculumEnrollmentListQueryHandler
        : IRequestHandler<GetCurriculumEnrollmentListQuery, PageList<CurriculumEnrollmentModel>>
    {
        private readonly IClassroomUnitOfWork _unitOfWork;
        private readonly ICurriculumCacheService _curriculumCache;

        public GetCurriculumEnrollmentListQueryHandler(
            IClassroomUnitOfWork unitOfWork,
            ICurriculumCacheService curriculumCache
        )
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _curriculumCache = curriculumCache ?? throw new ArgumentNullException(nameof(curriculumCache));
        }

        public async Task<PageList<CurriculumEnrollmentModel>> Handle(
            GetCurriculumEnrollmentListQuery request,
            CancellationToken cancellationToken
        )
        {
            var param = request.CurriculumEnrollmentParams;

            // 1. Get curriculum enrollments for user
            var enrollments = await _unitOfWork.CurriculumEnrollments.GetByPageFilter(
                pageRequest: new PageRequest
                {
                    PageNumber = param.PageNumber,
                    PageSize = param.PageSize,
                },
                sortExpression: e => e.EnrolledAt,
                projectionFunc: e => e.Include(c => c.Certificates),
                predicate: e =>
                    (!param.StudentId.HasValue || e.StudentId == param.StudentId)
                    && (!param.CertificateId.HasValue || e.Certificates.Any(c => c.Id == param.CertificateId))
                    && (string.IsNullOrEmpty(param.VerificationCode) || e.Certificates.Any(c => c.VerificationCode == param.VerificationCode))
                    && (!param.CurriculumId.HasValue || e.CurriculumId == param.CurriculumId)
                    && (
                        param.Status.HasValue
                            ? e.Status == param.Status.Value
                            : e.Status != Domain.Enums.EnrollmentStatus.Dropped
                    ),
                cancellationToken: cancellationToken
            );

            var curriculumIds = enrollments.Items.Select(e => e.CurriculumId).Distinct().ToList();
            var curriculumTasks = curriculumIds.ToDictionary(
                id => id,
                id => _curriculumCache.GetByIdAsync(id, cancellationToken)
            );
            await Task.WhenAll(curriculumTasks.Values);

            // Get all courseIds in all curriculums
            var allCourseIds = curriculumTasks.Values
                .SelectMany(t => t.Result?.Courses ?? new List<CourseDetail>())
                .Select(c => c.Id)
                .Distinct()
                .ToList();

            // Get all course enrollments for user and these courses
            var studentId = param.StudentId ?? Guid.Empty;
            var courseEnrollments = await _unitOfWork.CourseEnrollments.FindAsync(
                ce => ce.StudentId == studentId && allCourseIds.Contains(ce.CourseId),
                cancellationToken
            );
            var courseEnrollmentDict = courseEnrollments.ToDictionary(ce => ce.CourseId);

            // Get all certificates for user
            var curriculumEnrollmentIds = enrollments.Items.Select(e => e.Id).ToList();
            var courseEnrollmentIds = courseEnrollments.Select(ce => ce.Id).ToList();
            var certificates = await _unitOfWork.Certificates.FindAsync(
                c => c.UserId == studentId &&
                    (c.CurriculumEnrollmentId.HasValue && curriculumEnrollmentIds.Contains(c.CurriculumEnrollmentId.Value)
                    || c.CourseEnrollmentId.HasValue && courseEnrollmentIds.Contains(c.CourseEnrollmentId.Value)),
                cancellationToken
            );
            var certByCurriculum = certificates
                .Where(c => c.CertificateType == Classroom.Domain.Enums.CertificateType.Curriculum && c.CurriculumEnrollmentId.HasValue)
                .ToDictionary(c => c.CurriculumEnrollmentId!.Value);
            var certByCourse = certificates
                .Where(c => c.CertificateType == Classroom.Domain.Enums.CertificateType.Course && c.CourseEnrollmentId.HasValue)
                .ToDictionary(c => c.CourseEnrollmentId!.Value);

            // 2. Build response
            var result = enrollments.Items.Select(enrollment =>
            {
                var curriculum = curriculumTasks[enrollment.CurriculumId].Result;
                var curriculumCertUrl = certByCurriculum.TryGetValue(enrollment.Id, out var cert) ? cert.CertificateUrl : null;
                var curriculumCertId = certByCurriculum.TryGetValue(enrollment.Id, out var cert2) ? cert2.Id : (int?)null;
                var curriculumCertCode = certByCurriculum.TryGetValue(enrollment.Id, out var cert3) ? cert3.VerificationCode : null;

                var courses = curriculum?.Courses.Select(course =>
                {
                    courseEnrollmentDict.TryGetValue(course.Id, out var courseEnrollment);
                    Certificate? courseCert = null;
                    string? courseCertUrl = null;
                    if (courseEnrollment != null && certByCourse.TryGetValue(courseEnrollment.Id, out var foundCert))
                    {
                        courseCert = foundCert;
                        courseCertUrl = foundCert.CertificateUrl;
                    }

                    return new CourseEnrollmentModel
                    {
                        Id = courseEnrollment?.Id ?? 0,
                        StudentId = studentId.ToString(),
                        StudentName = enrollment.Certificates.FirstOrDefault()?.UserName ?? "",
                        CourseId = course.Id,
                        CourseTitle = course.Title,
                        CoverImageUrl = course.ImageUrl,
                        Description = course.Description,
                        EnrolledAt = courseEnrollment?.EnrolledAt ?? default,
                        CompletedAt = courseEnrollment?.CompletedAt,
                        Status = courseEnrollment == null ? "not_enrolled" : courseEnrollment.Status.ToString(),
                        FinalScore = courseEnrollment?.FinalScore,
                        VerificationCode = courseCert?.VerificationCode,
                        CertificateId = courseCert?.Id,
                        ProgressPercentage = courseEnrollment?.ProgressPercentage ?? 0,
                        CertificateUrl = courseCertUrl
                    };
                }).ToList() ?? new List<CourseEnrollmentModel>();

                return new CurriculumEnrollmentModel
                {
                    Id = enrollment.Id,
                    StudentId = enrollment.StudentId.ToString(),
                    StudentName = enrollment.Certificates.FirstOrDefault()?.UserName ?? "",
                    CurriculumId = curriculum?.Id ?? 0,
                    CurriculumTitle = curriculum?.Title ?? "",
                    CoverImageUrl = curriculum?.ImageUrl,
                    Description = curriculum?.Description,
                    EnrolledAt = enrollment.EnrolledAt,
                    ProgressPercentage = enrollment.ProgressPercentage,
                    CompletedAt = enrollment.CompletedAt,
                    Status = enrollment.Status.ToString(),
                    CertificateUrl = curriculumCertUrl,
                    CertificateId = curriculumCertId,
                    VerificationCode = curriculumCertCode,
                    CourseEnrollments = courses
                };
            }).ToList();

            return new PageList<CurriculumEnrollmentModel>(
                result,
                enrollments.PageNumber,
                enrollments.PageSize,
                enrollments.TotalCount
            );
        }
    }
}