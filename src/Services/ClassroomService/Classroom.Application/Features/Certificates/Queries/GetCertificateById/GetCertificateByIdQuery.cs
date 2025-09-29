using MediatR;
using Shared.Protos.Classroom;

namespace Classroom.Application.Features.Certificates.Queries.GetCertificateById
{
    public class GetCertificateByIdQuery(int id) : IRequest<GrpcCertificateResponse>
    {
        public int Id { get; } = id;
    }
}
