using MediatR;
using Product.Domain.Enums;
using Shared.Protos.Product;

namespace Product.Application.Features.PlanProducts.Queries.GetPlanProductList
{
    public class GetPlanProductListQuery : IRequest<GrpcPagedPlanProductsResponse>
    {
        public int? PageNumber { get; set; }
        public int? PageSize { get; set; }
        public string? Search { get; set; }
        public string? OrderBy { get; set; }
        public bool IsDescending { get; set; } = false;
        public Domain.Enums.PlanProductStatus? Status { get; set; }
        public AudienceType? AudienceType { get; set; }
    }
}
