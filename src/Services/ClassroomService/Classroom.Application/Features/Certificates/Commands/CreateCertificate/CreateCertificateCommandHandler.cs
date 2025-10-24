using Classroom.Application.Common.Interfaces;
using Classroom.Application.Common.Interfaces.Cache;
using MediatR;
using Shared.Protos.Classroom;
using System.Security.Cryptography;
using System.Text;

namespace Classroom.Application.Features.Certificates.Commands.CreateCertificate
{
    public class CreateCertificateCommandHandler
        : IRequestHandler<CreateCertificateCommand, GrpcCertificateResponse>
    {
        private readonly IClassroomUnitOfWork _unitOfWork;
        private readonly ICourseCacheService _courseCache;
        private readonly ICurriculumCacheService _curriculumCache;

        public CreateCertificateCommandHandler(
            IClassroomUnitOfWork unitOfWork,
            ICurriculumCacheService curriculumCache,
            ICourseCacheService courseCache
        )
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _curriculumCache = curriculumCache ?? throw new ArgumentNullException(nameof(curriculumCache));
            _courseCache = courseCache ?? throw new ArgumentNullException(nameof(courseCache));
        }

        public async Task<GrpcCertificateResponse> Handle(
            CreateCertificateCommand request,
            CancellationToken cancellationToken
        )
        {
            int? enrollmentId = null;
            string certificateName;
            string code;

            if (request.CertificateType == Domain.Enums.CertificateType.Course)
            {
                if (!request.CourseEnrollmentId.HasValue)
                    throw new ArgumentException("EnrollmentId is required for course certificate.");

                var enrollment = await _unitOfWork.CourseEnrollments
                    .FindByIdAsync(request.CourseEnrollmentId.Value, cancellationToken);
                if (enrollment == null)
                    throw new ArgumentException("Course enrollment not found.");

                enrollmentId = enrollment.Id;
                var course = await _courseCache.GetByIdAsync(enrollment.CourseId, cancellationToken);
                certificateName = course?.Title ?? "Course Certificate";
                code = course?.Code ?? "COURSE";
            }
            else if (request.CertificateType == Domain.Enums.CertificateType.Curriculum)
            {
                if (!request.CurriculumEnrollmentId.HasValue)
                    throw new ArgumentException("CurriculumId is required for curriculum certificate.");

                var curriculumEnrollment = await _unitOfWork.CurriculumEnrollments
                    .FindByIdAsync(request.CurriculumEnrollmentId.Value, cancellationToken);
                if (curriculumEnrollment == null)
                    throw new ArgumentException("Curriculum enrollment not found.");

                enrollmentId = curriculumEnrollment.Id;
                var curriculum = await _curriculumCache.GetByIdAsync(curriculumEnrollment.CurriculumId, cancellationToken);
                certificateName = curriculum?.Title ?? "Curriculum Certificate";
                code = curriculum?.Code ?? "CURR";
            }
            else
            {
                throw new ArgumentException("Invalid certificate type.");
            }

            var issuedAt = DateTime.UtcNow;

            var verificationCode = GenerateVerificationCode(
                request.CertificateType,
                request.User.UserId,
                code,
                issuedAt
            );

            // Create certificate entity
            var certificate = new Domain.Entities.Certificate
            {
                UserId = Guid.Parse(request.User.UserId),
                VerificationCode = verificationCode,
                CourseEnrollmentId = enrollmentId,
                CertificateType = request.CertificateType
            };
            if (request.CertificateType == Domain.Enums.CertificateType.Course)
            {
                certificate.CourseEnrollmentId = enrollmentId;
            }
            else if (request.CertificateType == Domain.Enums.CertificateType.Curriculum)
            {
                certificate.CurriculumEnrollmentId = enrollmentId;
            }
            else
            {
                throw new ArgumentException("Invalid certificate type.");
            }

            await _unitOfWork.Certificates.AddAsync(certificate, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new GrpcCertificateResponse
            {
                Certificate = new GrpcCertificateModel
                {
                    Id = certificate.Id,
                    UserId = certificate.UserId.ToString(),
                    CourseEnrollmentId = certificate.CourseEnrollmentId,
                    CurriculumEnrollmentId = certificate.CurriculumEnrollmentId,
                    CertificateType = request.CertificateType.ToString(),
                    IssueDate = Google.Protobuf.WellKnownTypes.Timestamp.FromDateTimeOffset(
                        certificate.IssueDate
                    ),
                    VerificationCode = certificate.VerificationCode
                }
            };
        }

        private string GenerateVerificationCode(
            Domain.Enums.CertificateType type,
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
                Domain.Enums.CertificateType.Course => "C",
                Domain.Enums.CertificateType.Curriculum => "CR",
                _ => "X"
            };

            return $"{prefix}-{sb.ToString().PadLeft(12, '0')}";
        }

    }
}