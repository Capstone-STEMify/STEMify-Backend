using Google.Protobuf.WellKnownTypes;
using MediatR;
using Order.Application.Common.Interfaces;
using Order.Application.Common.Interfaces.Cache;
using Order.Domain.Entities;
using Shared.Protos.Order;
using System.Linq;

namespace Order.Application.Commands.OrganizationSubscriptionOrders.CreateOrganizationSubscriptionOrder
{
    public class CreateOrganizationSubscriptionOrderCommandHandler : IRequestHandler<CreateOrganizationSubscriptionOrderCommand, GrpcOrganizationSubscriptionOrderModel>
    {
        private readonly IOrderUnitOfWork _unitOfWork;
        private readonly ICurriculumCacheService _curriculumCacheService;
        private readonly IPlanBillingCycleCacheService _planBillingCycleCacheService;

        public CreateOrganizationSubscriptionOrderCommandHandler(IOrderUnitOfWork unitOfWork, ICurriculumCacheService curriculumCacheService, IPlanBillingCycleCacheService planBillingCycleCacheService)
        {
            _unitOfWork = unitOfWork;
            _curriculumCacheService = curriculumCacheService;
            _planBillingCycleCacheService = planBillingCycleCacheService;
        }

        public async Task<GrpcOrganizationSubscriptionOrderModel> Handle(CreateOrganizationSubscriptionOrderCommand request, CancellationToken cancellationToken)
        {
            if (request.CurriculumIds != null && request.CurriculumIds.Count > 0)
            {
                foreach (var curriculumId in request.CurriculumIds)
                {
                    var curriculumExists = await _curriculumCacheService.GetCurriculumByIdAsync(curriculumId, cancellationToken);
                    if (curriculumExists == null)
                    {
                        throw new KeyNotFoundException($"Curriculum with ID {curriculumId} not found.");
                    }
                }
            }

            var planBillingCycle = await _planBillingCycleCacheService.GetPlanBillingCycleByIdAsync(request.PlanBillingCycleId, cancellationToken);
            if (planBillingCycle == null)
            {
                throw new KeyNotFoundException($"Plan Billing Cycle with ID {request.PlanBillingCycleId} not found.");
            }

            var grossAmount = (decimal)planBillingCycle.Price;
            var netAmount = grossAmount - (grossAmount * request.DiscountPercent / 100);

            var months = (int)planBillingCycle.BillingCycle;
            if (months <= 0)
                months = 12;

            var oso = new Domain.Entities.OrganizationSubscriptionOrder
            {
                OrganizationId = request.OrganizationId,
                PlanBillingCycleId = request.PlanBillingCycleId,
                ContractId = request.ContractId,
                ParentSubscriptionId = request.ParentSubscriptionId,
                PlanName = planBillingCycle.Name,
                GrossAmount = grossAmount,
                NetAmount = netAmount,
                DiscountPercent = request.DiscountPercent,
                StartDate = request.StartDate,
                EndDate = request.StartDate.AddMonths(months),
                MaxStudentSeats = request.MaxStudentSeats,
                MaxTeacherSeats = request.MaxTeacherSeats,
                CurriculumCount = request.CurriculumIds?.Count ?? 0,
                SubscriptionOrderCurriculums = request.CurriculumIds?.Select(cid => new SubscriptionOrderCurriculum
                {
                    CurriculumId = cid
                }).ToList() ?? new List<SubscriptionOrderCurriculum>()
            };

            await _unitOfWork.OrganizationSubscriptionOrders.AddAsync(oso, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var response = new GrpcOrganizationSubscriptionOrderModel
            {
                Id = oso.Id,
                OrganizationId = oso.OrganizationId,
                PlanBillingCycleId = oso.PlanBillingCycleId,
                ContractId = oso.ContractId,
                ParentSubscriptionId = oso.ParentSubscriptionId,
                PlanName = oso.PlanName,
                GrossAmount = (double)oso.GrossAmount,
                NetAmount = (double)oso.NetAmount,
                DiscountPercent = (double)oso.DiscountPercent,
                Status = oso.Status.ToString(),
                StartDate = Timestamp.FromDateTimeOffset(oso.StartDate),
                EndDate = Timestamp.FromDateTimeOffset(oso.EndDate),
                CurriculumCount = oso.CurriculumCount,
                MaxTeacherSeats = request.MaxTeacherSeats,
                MaxStudentSeats = request.MaxStudentSeats,
                CreatedDate = Timestamp.FromDateTimeOffset(oso.CreatedDate),
                LastModifiedDate = oso.LastModifiedDate.HasValue
                    ? Timestamp.FromDateTimeOffset(oso.LastModifiedDate.Value)
                    : null,
            };

            return response;
        }
    }
}