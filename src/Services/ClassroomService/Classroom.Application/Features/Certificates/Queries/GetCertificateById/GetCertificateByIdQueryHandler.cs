using Classroom.Application.Common.Interfaces;
using Classroom.Application.Common.Interfaces.Cache;
using Classroom.Application.Specifications.Certificates;
using MediatR;
using Shared.Exceptions;
using Shared.Protos.Classroom;

namespace Classroom.Application.Features.Certificates.Queries.GetCertificateById
{
    public class GetCertificateByIdQueryHandler
        : IRequestHandler<GetCertificateByIdQuery, GrpcCertificateResponse>
    {
        private readonly IClassroomUnitOfWork _unitOfWork;
        private readonly IUserCacheService _userCache;

        public GetCertificateByIdQueryHandler(
            IClassroomUnitOfWork unitOfWork,
            IUserCacheService userCache
        )
        {
            _userCache = userCache ?? throw new ArgumentNullException(nameof(userCache));
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }

        public async Task<GrpcCertificateResponse> Handle(
            GetCertificateByIdQuery request,
            CancellationToken cancellationToken
        )
        {
            var certificate = await _unitOfWork.Certificates.FirstOrDefaultAsync(
                new CertificateByIdSpecification(request.Id),
                cancellationToken
            );

            if (certificate == null)
            {
                throw new NotFoundException($"Certificate with ID {request.Id} not found.");
            }

            var student = await _userCache.GetByIdAsync(certificate.UserId, cancellationToken);
            if (student == null)
                throw new ArgumentException("Student not found.");

            return new GrpcCertificateResponse
            {
                Certificate = new GrpcCertificateModel()
                {
                    Id = certificate.Id,
                    UserId = certificate.UserId.ToString(),
                    CourseEnrollmentId = certificate.CourseEnrollmentId,
                    CurriculumEnrollmentId = certificate.CurriculumEnrollmentId,
                    CertificateType = MapToProtoCertificateType(certificate.CertificateType),
                    IssueDate = Google.Protobuf.WellKnownTypes.Timestamp.FromDateTimeOffset(
                        certificate.IssueDate
                    ),
                    VerificationCode = certificate.VerificationCode,
                    CertificateUrl = certificate.CertificateUrl,
                }
            };
        }

        private Shared.Protos.Classroom.CertificateType MapToProtoCertificateType(Classroom.Domain.Enums.CertificateType type)
        {
            return type switch
            {
                Classroom.Domain.Enums.CertificateType.Course => Shared.Protos.Classroom.CertificateType.Course,
                Classroom.Domain.Enums.CertificateType.Curriculum => Shared.Protos.Classroom.CertificateType.Curriculum,
                _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
            };
        }
    }
}
