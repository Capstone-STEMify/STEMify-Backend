using MediatR;
using Shared.Protos.Product;

namespace Product.API.Services
{
    public class PlanProductGrpcService : GrpcPlanProduct.GrpcPlanProductBase
    {
        private readonly IMediator _mediator;
        public PlanProductGrpcService(IMediator mediator)
        {
            _mediator = mediator;
        }
    }
}
