using MediatR;
using Order.Application.Common.Interfaces;

namespace Order.Application.Commands.LicenseAssignments.DeleteLicenseAssignment
{
    public class DeleteLicenseAssignmentCommandHandler : IRequestHandler<DeleteLicenseAssignmentCommand>
    {
        private readonly IOrderUnitOfWork _unitOfWork;

        public DeleteLicenseAssignmentCommandHandler(IOrderUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(DeleteLicenseAssignmentCommand request, CancellationToken cancellationToken)
        {
            var licenseAssignment = await _unitOfWork.LicenseAssignments.FindByIdAsync(request.Id, cancellationToken);

            if (licenseAssignment == null)
            {
                throw new KeyNotFoundException($"LicenseAssignment with Id {request.Id} not found.");
            }

            await _unitOfWork.LicenseAssignments.DeleteAsync(licenseAssignment, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}