using Google.Protobuf.WellKnownTypes;
using MediatR;
using Order.Application.Common.Interfaces;
using Shared.Protos.Order;

namespace Order.Application.Commands.LicenseAssignments.UpdateLicenseAssignment
{
    public class UpdateLicenseAssignmentCommandHandler : IRequestHandler<UpdateLicenseAssignmentCommand, GrpcLicenseAssignmentModel>
    {
        private readonly IOrderUnitOfWork _unitOfWork;

        public UpdateLicenseAssignmentCommandHandler(IOrderUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<GrpcLicenseAssignmentModel> Handle(UpdateLicenseAssignmentCommand request, CancellationToken cancellationToken)
        {
            var licenseAssignment = await _unitOfWork.LicenseAssignments.FindByIdAsync(request.Id, cancellationToken);
            if (licenseAssignment == null)
                throw new KeyNotFoundException($"LicenseAssignment with ID {request.Id} not found.");

            if (request.Status.HasValue)
            {
                licenseAssignment.Status = request.Status.Value;
            }

            if (request.Status.HasValue && request.Status.Value == Domain.Enums.LicenseAssignmentStatus.Revoked && !licenseAssignment.RevokedAt.HasValue)
            {
                licenseAssignment.RevokedAt = DateTime.UtcNow;
            }

            await _unitOfWork.LicenseAssignments.UpdateAsync(licenseAssignment, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var response = new GrpcLicenseAssignmentModel
            {
                Id = licenseAssignment.Id,
                OrganizationSubscriptionOrderId = licenseAssignment.OrganizationSubscriptionOrderId,
                UserId = licenseAssignment.OrganizationUserId,
                Status = licenseAssignment.Status.ToString(),
                Type = licenseAssignment.LicenseType.ToString(),
                AssignedAt = Timestamp.FromDateTimeOffset(new DateTimeOffset(licenseAssignment.AssignedAt)),
                RevokedAt = licenseAssignment.RevokedAt.HasValue
                    ? Timestamp.FromDateTimeOffset(new DateTimeOffset(licenseAssignment.RevokedAt.Value))
                    : null
            };

            return response;
        }
    }
}