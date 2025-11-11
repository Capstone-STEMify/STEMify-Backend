using MediatR;
using Microsoft.EntityFrameworkCore;
using Order.Application.Common.Interfaces;
using Order.Application.Models;
using Order.Domain.Enums;

namespace Order.Application.Queries.OrganizationSubscriptionOrders.GetExpiringSubscriptions
{
    public class GetExpiringSubscriptionsQueryHandler
        : IRequestHandler<GetExpiringSubscriptionsQuery, List<ExpiringSubscriptionDto>>
    {
        private readonly IOrderUnitOfWork _unitOfWork;

        public GetExpiringSubscriptionsQueryHandler(IOrderUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<ExpiringSubscriptionDto>> Handle(
            GetExpiringSubscriptionsQuery request,
            CancellationToken cancellationToken)
        {
            var now = DateTime.UtcNow;
            var expiryThreshold = now.AddDays(request.WarningDays);

            // Query subscriptions that are:
            // 1. Active
            // 2. Expiring within the warning period (EndDate between now and now + warningDays)
            // 3. Optional: Filter by OrganizationId
            var query = _unitOfWork.OrganizationSubscriptionOrders
                .AsQueryable()
                .Include(s => s.Organization)
                .Include(s => s.LicenseAssignments)
                .Where(s => s.Status == OrganizationSubscriptionOrderStatus.Active
                    && s.EndDate >= now
                    && s.EndDate <= expiryThreshold);

            if (request.OrganizationId.HasValue)
            {
                query = query.Where(s => s.OrganizationId == request.OrganizationId.Value);
            }

            var subscriptions = await query.ToListAsync(cancellationToken);

            // Map to DTO with calculated fields
            var result = subscriptions.Select(s => new ExpiringSubscriptionDto
            {
                SubscriptionOrderId = s.Id,
                OrganizationId = s.OrganizationId,
                OrganizationName = s.Organization?.Name ?? $"Organization {s.OrganizationId}",
                PlanName = s.PlanName,
                ExpiryDate = s.EndDate,
                DaysUntilExpiry = (int)(s.EndDate - now).TotalDays,
                MaxStudentSeats = s.MaxStudentSeats,
                MaxTeacherSeats = s.MaxTeacherSeats,
                CurrentStudentSeats = s.LicenseAssignments?.Count(la =>
                    la.LicenseType == LicenseType.Student &&
                    (la.Status == LicenseAssignmentStatus.Active ||
                     la.Status == LicenseAssignmentStatus.Pending)) ?? 0,
                CurrentTeacherSeats = s.LicenseAssignments?.Count(la =>
                    la.LicenseType == LicenseType.Teacher &&
                    (la.Status == LicenseAssignmentStatus.Active ||
                     la.Status == LicenseAssignmentStatus.Pending)) ?? 0
            }).ToList();

            return result;
        }
    }
}
