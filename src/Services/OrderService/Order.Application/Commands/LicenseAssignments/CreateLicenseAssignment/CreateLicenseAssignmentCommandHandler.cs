using Google.Protobuf.WellKnownTypes;
using MediatR;
using Order.Application.Common.Interfaces;
using Order.Application.Common.Interfaces.Cache;
using Order.Application.Specifications;
using Order.Domain.Entities;
using Shared.Protos.Order;

namespace Order.Application.Commands.LicenseAssignments.CreateLicenseAssignment
{
    public class CreateLicenseAssignmentCommandHandler : IRequestHandler<CreateLicenseAssignmentCommand, GrpcLicenseAssignmentModel>
    {
        private readonly IOrderUnitOfWork _unitOfWork;
        private readonly IUserCacheService _userCacheService;

        public CreateLicenseAssignmentCommandHandler(IOrderUnitOfWork unitOfWork, IUserCacheService userCacheService)
        {
            _unitOfWork = unitOfWork;
            _userCacheService = userCacheService;
        }

        public async Task<GrpcLicenseAssignmentModel> Handle(CreateLicenseAssignmentCommand request, CancellationToken cancellationToken)
        {
            var subscription = await _unitOfWork.OrganizationSubscriptionOrders.FindByIdAsync(request.SubscriptionOrderId, cancellationToken);
            if (subscription == null)
                throw new KeyNotFoundException($"Subscription order with ID {request.SubscriptionOrderId} not found.");

            if (!Guid.TryParse(request.UserId, out var userGuid))
                throw new ArgumentException("UserId must be a valid GUID.", nameof(request.UserId));

            var userExists = await _userCacheService.GetByIdAsync(userGuid, cancellationToken);
            if (userExists == null)
                throw new KeyNotFoundException($"User with ID {request.UserId} not found.");

            var existsSpec = new LicenseAssignmentBySubscriptionUserAndTypeSpecification(request.SubscriptionOrderId, request.UserId, request.LicenseType);
            var alreadyAssigned = await _unitOfWork.LicenseAssignments.AnyAsync(existsSpec, cancellationToken);

            if (alreadyAssigned)
                throw new InvalidOperationException("A license of the same type is already assigned to this user for the subscription.");

            if (request.LicenseType == Domain.Enums.LicenseType.Student)
            {
                var studentSpec = new ActiveOrPendingBySubscriptionAndTypeSpecification(request.SubscriptionOrderId, Domain.Enums.LicenseType.Student);
                var currentStudentSeats = await _unitOfWork.LicenseAssignments.CountAsync(studentSpec, cancellationToken);

                if (subscription.MaxStudentSeats > 0 && currentStudentSeats >= subscription.MaxStudentSeats)
                    throw new InvalidOperationException("No available student seats for this subscription.");
            }

            if (request.LicenseType == Domain.Enums.LicenseType.Teacher)
            {
                var teacherSpec = new ActiveOrPendingBySubscriptionAndTypeSpecification(request.SubscriptionOrderId, Domain.Enums.LicenseType.Teacher);
                var currentTeacherSeats = await _unitOfWork.LicenseAssignments.CountAsync(teacherSpec, cancellationToken);

                if (subscription.MaxTeacherSeats > 0 && currentTeacherSeats >= subscription.MaxTeacherSeats)
                    throw new InvalidOperationException("No available teacher seats for this subscription.");
            }

            // Create license assignment
            var licenseAssignment = new LicenseAssignment
            {
                OrganizationSubscriptionOrderId = request.SubscriptionOrderId,
                UserId = request.UserId,
                AssignedAt = DateTime.UtcNow,
                RevokedAt = null,
                Status = Domain.Enums.LicenseAssignmentStatus.Active,
                LicenseType = request.LicenseType
            };

            await _unitOfWork.LicenseAssignments.AddAsync(licenseAssignment, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var response = new GrpcLicenseAssignmentModel
            {
                Id = licenseAssignment.Id,
                OrganizationSubscriptionOrderId = licenseAssignment.OrganizationSubscriptionOrderId,
                UserId = licenseAssignment.UserId,
                Status = licenseAssignment.Status.ToString(),
                Type = licenseAssignment.LicenseType.ToString(),
                AssignedAt = Timestamp.FromDateTimeOffset(new DateTimeOffset(licenseAssignment.AssignedAt)),
                RevokedAt = null
            };

            return response;
        }
    }
}