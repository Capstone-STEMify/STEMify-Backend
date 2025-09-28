using Ardalis.Specification;

namespace Classroom.Application.Specifications.Certificates
{
    public class CertificateSpecification : Specification<Domain.Entities.Certificate>
    {
        public CertificateSpecification(CertificateParams classroomParams)
        {
        }
    }

    public class CertificateByIdSpecification : Specification<Domain.Entities.Certificate>
    {
        public CertificateByIdSpecification(int id)
        {
        }
    }
}
