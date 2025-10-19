using MediatR;
using Shared.Protos.Product;

namespace Product.Application.Features.Plans.Queries.GetPlanList
{
    public class GetPlanListQuery : IRequest<GrpcPagedPlanResponse>
    {
        public string? Search { get; set; }
        public int? PageNumber { get; set; }
        public int? PageSize { get; set; }
        public string? OrderBy { get; set; }
        public bool IsDescending { get; set; }
    }
}
