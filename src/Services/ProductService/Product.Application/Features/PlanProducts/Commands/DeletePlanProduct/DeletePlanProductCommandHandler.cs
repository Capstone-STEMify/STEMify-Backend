using MediatR;
using Microsoft.Extensions.Logging;
using Product.Application.Common.Interfaces;
using Product.Application.Features.PlanProducts.Commands.UpdatePlanProduct;
using Shared.Exceptions;

namespace Product.Application.Features.PlanProducts.Commands.DeletePlanProduct
{
    public class DeletePlanProductCommandHandler : IRequestHandler<DeletePlanProductCommand, bool>
    {
        private readonly IProductUnitOfWork _unitOfWork;
        private readonly ILogger<UpdatePlanProductCommandHandler> _logger;
        public DeletePlanProductCommandHandler(IProductUnitOfWork unitOfWork, ILogger<UpdatePlanProductCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }
        public async Task<bool> Handle(DeletePlanProductCommand request, CancellationToken cancellationToken)
        {
            var plan = await _unitOfWork.PlanProducts.FindByIdAsync(request.Id, cancellationToken);

            if (plan == null)
            {
                throw new NotFoundException($"plan product with ID {request.Id} not found.");
            }

            plan.Status = Domain.Enums.PlanProductStatus.Archived;
            await _unitOfWork.PlanProducts.UpdateAsync(plan, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Plan product {EducationalProductId} deleted successfully", plan.Id);
            return true;
        }
    }
}
