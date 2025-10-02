using MediatR;
using Shared.Protos.Product;

namespace Product.Application.Features.PlanProducts.Queries.GetPlanProductById
{
    public class GetPlanProductByIdQuery : IRequest<GrpcPlanProductResponse>
    {
        public int Id { get; set; }
    }
}
