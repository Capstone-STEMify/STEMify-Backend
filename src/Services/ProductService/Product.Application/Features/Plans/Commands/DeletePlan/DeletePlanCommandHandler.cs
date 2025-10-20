using MediatR;
using Product.Application.Common.Interfaces;

namespace Product.Application.Features.Plans.Commands.DeletePlan
{
    public class DeletePlanCommandHandler : IRequestHandler<DeletePlanCommand, bool>
    {
        private readonly IProductUnitOfWork _unitOfWork;

        public DeletePlanCommandHandler(IProductUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(DeletePlanCommand request, CancellationToken cancellationToken)
        {
            var plan = await _unitOfWork.Plans.FindByIdAsync(
                request.Id,
                cancellationToken
            );
            if (plan == null)
                throw new KeyNotFoundException($"Plan with ID {request.Id} not found.");

            // Delete related PlanCurriculums
            var planCurriculums = await _unitOfWork.PlanCurriculums.FindAsync(
                pc => pc.PlanId == plan.Id,
                cancellationToken
            );
            if (planCurriculums != null && planCurriculums.Any())
            {
                await _unitOfWork.PlanCurriculums.DeleteRangeAsync(planCurriculums.ToList(), cancellationToken);
            }

            // Delete related PlanBillingCycles
            var billingCycles = await _unitOfWork.PlanBillingCycles.FindAsync(
                bc => bc.PlanId == plan.Id,
                cancellationToken
            );
            if (billingCycles != null && billingCycles.Any())
            {
                await _unitOfWork.PlanBillingCycles.DeleteRangeAsync(billingCycles.ToList(), cancellationToken);
            }
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            // Finally delete the plan itself
            await _unitOfWork.Plans.DeleteAsync(plan, cancellationToken);

            return (await _unitOfWork.SaveChangesAsync(cancellationToken)) > 0;
        }
    }
}