using MediatR;
using Shared.Protos.Resource;

namespace Resource.Application.Queries.Component
{
    public class QueryComponentsQuery : IRequest<PagedComponentList>
    {
        public string Search { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public string OrderBy { get; set; }
        public int? KitId { get; set; }
        public bool? IsMainComponent { get; set; }
    }
}
