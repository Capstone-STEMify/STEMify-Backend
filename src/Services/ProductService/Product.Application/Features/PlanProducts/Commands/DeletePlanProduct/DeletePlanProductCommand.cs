using MediatR;

namespace Product.Application.Features.PlanProducts.Commands.DeletePlanProduct
{
    public class DeletePlanProductCommand : IRequest<bool>
    {
        public int Id { get; set; }
    }
}
