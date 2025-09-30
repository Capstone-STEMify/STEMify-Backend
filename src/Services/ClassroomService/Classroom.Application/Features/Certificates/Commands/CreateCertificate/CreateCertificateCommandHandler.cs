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
        private readonly IUserCacheService _userCache;
        private readonly ICourseCacheService _courseCache;
        private readonly ICurriculumCacheService _curriculumCache;

        public CreateCertificateCommandHandler(
            IClassroomUnitOfWork unitOfWork,
            IUserCacheService userCache,
            ICurriculumCacheService curriculumCache,
            ICourseCacheService courseCache
        )
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _userCache = userCache ?? throw new ArgumentNullException(nameof(userCache));
            _curriculumCache = curriculumCache ?? throw new ArgumentNullException(nameof(curriculumCache));
            _courseCache = courseCache ?? throw new ArgumentNullException(nameof(courseCache));
        }

        public async Task<GrpcCertificateResponse> Handle(
            CreateCertificateCommand request,
            CancellationToken cancellationToken
        )
        {
            // Get student info
            var student = await _userCache.GetByIdAsync(request.UserId, cancellationToken);
            if (student == null)
                throw new ArgumentException("Student not found.");

            int? enrollmentId = null;
            string certificateName;
            string code;

            if (request.CertificateType == CertificateType.Course)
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
            else if (request.CertificateType == CertificateType.Curriculum)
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
                student.UserId,
                code,
                issuedAt
            );

            // Create certificate entity
            var certificate = new Classroom.Domain.Entities.Certificate
            {
                UserId = request.UserId,
                VerificationCode = verificationCode,
                CourseEnrollmentId = enrollmentId,
                CertificateType = MapCertificateType(request.CertificateType)
            };
            if (request.CertificateType == CertificateType.Course)
            {
                certificate.CourseEnrollmentId = enrollmentId;
            }
            else if (request.CertificateType == CertificateType.Curriculum)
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
                    CertificateType = request.CertificateType,
                    IssueDate = Google.Protobuf.WellKnownTypes.Timestamp.FromDateTimeOffset(
                        certificate.IssueDate
                    ),
                    VerificationCode = certificate.VerificationCode
                }
            };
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

        private Classroom.Domain.Enums.CertificateType MapCertificateType(Shared.Protos.Classroom.CertificateType protoType)
        {
            return protoType switch
            {
                Shared.Protos.Classroom.CertificateType.Course => Classroom.Domain.Enums.CertificateType.Course,
                Shared.Protos.Classroom.CertificateType.Curriculum => Classroom.Domain.Enums.CertificateType.Curriculum,
                _ => throw new ArgumentOutOfRangeException(nameof(protoType), protoType, null)
            };
        }
    }
}