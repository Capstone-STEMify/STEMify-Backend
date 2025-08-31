using MediatR;
using Shared.Protos.Resource;

namespace Resource.Application.Queries.Kit
{
    public class QueryKitsQuery : IRequest<PagedKitList>
    {
        public string Search { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public string OrderBy { get; set; }
    }
}
