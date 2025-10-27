using Google.Protobuf.WellKnownTypes;
using MediatR;
using Order.Application.Common.Interfaces;
using Order.Application.Specifications;
using Shared.Protos.Order;

namespace Order.Application.Queries.LicenseAssignments.GetLicenseAssignmentById
{
    public class GetLicenseAssignmentByIdQueryHandler
        : IRequestHandler<GetLicenseAssignmentByIdQuery, GrpcLicenseAssignmentDetail>
    {
        private readonly IOrderUnitOfWork _unitOfWork;

        public GetLicenseAssignmentByIdQueryHandler(IOrderUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<GrpcLicenseAssignmentDetail> Handle(
            GetLicenseAssignmentByIdQuery request,
            CancellationToken cancellationToken
        )
        {
            var spec = new LicenseAssignmentByIdSpecification(request.Id);

            var licenseAssignment = await _unitOfWork.LicenseAssignments.FirstOrDefaultAsync(spec, cancellationToken);

            if (licenseAssignment == null)
            {
                throw new KeyNotFoundException($"LicenseAssignment with ID {request.Id} not found.");
            }

            var grpcLicenseAssignment = new GrpcLicenseAssignmentDetail
            {
                Id = licenseAssignment.Id,
                OrganizationSubscriptionOrderId = licenseAssignment.OrganizationSubscriptionOrderId,
                UserId = licenseAssignment.UserId,
                Status = licenseAssignment.Status.ToString(),
                Type = licenseAssignment.LicenseType.ToString(),
                AssignedAt = Timestamp.FromDateTimeOffset(licenseAssignment.AssignedAt),
                RevokedAt = licenseAssignment.RevokedAt.HasValue
                        ? Timestamp.FromDateTimeOffset(licenseAssignment.RevokedAt.Value)
                        : null
            };

            return grpcLicenseAssignment;
        }
    }
}