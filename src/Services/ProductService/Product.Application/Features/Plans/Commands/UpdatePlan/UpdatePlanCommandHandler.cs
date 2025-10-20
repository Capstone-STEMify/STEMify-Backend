using Google.Protobuf.WellKnownTypes;
using MediatR;
using Product.Application.Common.Interfaces;
using Product.Application.Common.Interfaces.Cache;
using Product.Domain.Entities;
using Shared.Protos.Product;

namespace Product.Application.Features.Plans.Commands.UpdatePlan
{
    public class UpdatePlanCommandHandler : IRequestHandler<UpdatePlanCommand, GrpcPlanModel>
    {
        private readonly IProductUnitOfWork _unitOfWork;
        private readonly ICurriculumCacheService _curriculumCacheService;

        public UpdatePlanCommandHandler(IProductUnitOfWork unitOfWork, ICurriculumCacheService curriculumCacheService)
        {
            _unitOfWork = unitOfWork;
            _curriculumCacheService = curriculumCacheService;
        }

        public async Task<GrpcPlanModel> Handle(UpdatePlanCommand request, CancellationToken cancellationToken)
        {
            var plan = await _unitOfWork.Plans.FindByIdAsync(request.Id, cancellationToken);
            if (plan == null)
                throw new KeyNotFoundException($"Plan with ID {request.Id} not found.");

            var isUpdatingAddonStatus = request.IsAddOn.HasValue;
            var newIsAddOn = request.IsAddOn ?? (await _unitOfWork.PlanBillingCycles.AnyAsync(
                pb => pb.PlanId == plan.Id && pb.IsAddOn,
                cancellationToken));

            if (!string.IsNullOrEmpty(request.Name))
                plan.Name = request.Name;

            if (request.Description != null)
                plan.Description = request.Description;

            if (request.AccessSupportDetail != null)
                plan.AccessSupportDetail = request.AccessSupportDetail;

            if (!newIsAddOn)
            {
                if (request.MaxStudentSeats.HasValue)
                    plan.MaxStudentSeats = request.MaxStudentSeats.Value;

                if (request.MaxTeacherSeats.HasValue)
                    plan.MaxTeacherSeats = request.MaxTeacherSeats.Value;
            }
            else
            {
                plan.MaxStudentSeats = null;
                plan.MaxTeacherSeats = null;
            }

            if (request.CurriculumIds != null)
            {
                foreach (var curriculumId in request.CurriculumIds)
                {
                    var curriculumExists = await _curriculumCacheService.GetCurriculumByIdAsync(
                        curriculumId,
                        cancellationToken);
                    if (curriculumExists == null)
                    {
                        throw new KeyNotFoundException($"Curriculum with ID {curriculumId} not found.");
                    }
                }

                var newCurriculumIds = request.CurriculumIds.Distinct().Where(id => id > 0).ToList();
                var existingCurriculumIds = plan.PlanCurriculums?.Select(pc => pc.CurriculumId).ToList() ?? new List<int>();

                var curriculumsToRemove = plan.PlanCurriculums?
                    .Where(pc => !newCurriculumIds.Contains(pc.CurriculumId))
                    .ToList() ?? new List<PlanCurriculum>();

                var curriculumIdsToAdd = newCurriculumIds
                    .Except(existingCurriculumIds)
                    .ToList();

                if (curriculumsToRemove.Any())
                {
                    foreach (var pc in curriculumsToRemove)
                    {
                        plan.PlanCurriculums?.Remove(pc);
                        await _unitOfWork.PlanCurriculums.DeleteAsync(pc, cancellationToken);
                    }
                }

                if (curriculumIdsToAdd.Any())
                {
                    foreach (var curriculumId in curriculumIdsToAdd)
                    {
                        var newPlanCurriculum = new PlanCurriculum
                        {
                            PlanId = plan.Id,
                            CurriculumId = curriculumId
                        };
                        plan.PlanCurriculums?.Add(newPlanCurriculum);
                        await _unitOfWork.PlanCurriculums.AddAsync(newPlanCurriculum, cancellationToken);
                    }
                }

                plan.CurriculumCount = plan.PlanCurriculums?.Count ?? 0;
            }

            // ===== UPDATE BILLING CYCLES (IF ADDON STATUS CHANGED OR FIELDS PROVIDED) =====
            if (isUpdatingAddonStatus || request.BillingCycle.HasValue || request.Price.HasValue || request.PlanBillingCycleId.HasValue)
            {
                // Get existing billing cycles
                var existingBillingCycles = await _unitOfWork.PlanBillingCycles
                    .FindAsync(pbc => pbc.PlanId == plan.Id, cancellationToken);

                if (existingBillingCycles != null)
                {
                    // Delete old billing cycles
                    foreach (var bc in existingBillingCycles)
                    {
                        await _unitOfWork.PlanBillingCycles.DeleteAsync(bc, cancellationToken);
                    }
                    await _unitOfWork.SaveChangesAsync(cancellationToken);
                }

                var billingCycles = new List<PlanBillingCycle>();

                // Determine addon status for new cycles
                var finalIsAddOn = isUpdatingAddonStatus ? request.IsAddOn.Value : newIsAddOn;
                var finalPrice = request.Price ?? (existingBillingCycles?.FirstOrDefault()?.Price ?? 0);
                var finalBillingCycle = request.BillingCycle ?? Product.Domain.Enums.BillingCycle.Annual;
                var finalMaxStudentSeats = request.MaxStudentSeats;
                var finalMaxTeacherSeats = request.MaxTeacherSeats;

                if (finalIsAddOn && request.PlanBillingCycleId.HasValue)
                {
                    // Create single addon billing cycle
                    var pbc = new PlanBillingCycle
                    {
                        PlanId = plan.Id,
                        BillingCycle = finalBillingCycle,
                        Price = finalPrice,
                        MaxStudentSeats = finalMaxStudentSeats,
                        MaxTeacherSeats = finalMaxTeacherSeats,
                        IsAddOn = true,
                        ParentPlanBillingCycleId = request.PlanBillingCycleId.Value
                    };
                    billingCycles.Add(pbc);
                }
                else if (!finalIsAddOn)
                {
                    // Create both Annual and Semiannual cycles for non-addon plans
                    billingCycles.Add(new PlanBillingCycle
                    {
                        PlanId = plan.Id,
                        BillingCycle = Product.Domain.Enums.BillingCycle.Annual,
                        Price = finalPrice,
                        MaxStudentSeats = null,
                        MaxTeacherSeats = null,
                        IsAddOn = false,
                        ParentPlanBillingCycleId = null
                    });

                    billingCycles.Add(new PlanBillingCycle
                    {
                        PlanId = plan.Id,
                        BillingCycle = Product.Domain.Enums.BillingCycle.Semiannual,
                        Price = finalPrice,
                        MaxStudentSeats = null,
                        MaxTeacherSeats = null,
                        IsAddOn = false,
                        ParentPlanBillingCycleId = null
                    });
                }

                // Add new billing cycles
                foreach (var bc in billingCycles)
                {
                    await _unitOfWork.PlanBillingCycles.AddAsync(bc, cancellationToken);
                }
            }

            // Save all changes
            await _unitOfWork.Plans.UpdateAsync(plan, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Build response
            var responseCurriculumIds = plan.PlanCurriculums?
                .Select(pc => pc.CurriculumId)
                .ToList() ?? new List<int>();

            var response = new GrpcPlanModel
            {
                Id = plan.Id,
                Name = plan.Name,
                Description = plan.Description ?? string.Empty,
                AccessSupportDetail = plan.AccessSupportDetail ?? string.Empty,
                CurriculumCount = plan.CurriculumCount,
                MaxTeacherSeats = plan.MaxTeacherSeats ?? 0,
                MaxStudentSeats = plan.MaxStudentSeats ?? 0,
                CreatedDate = Timestamp.FromDateTimeOffset(plan.CreatedDate),
                LastModifiedDate = plan.LastModifiedDate.HasValue
                    ? Timestamp.FromDateTimeOffset(plan.LastModifiedDate.Value)
                    : null,
                CurriculumIds = { responseCurriculumIds }
            };

            return response;
        }
    }
}