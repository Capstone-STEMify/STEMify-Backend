using MediatR;
using Shared.Protos.Product;

namespace Product.Application.Features.Component.Queries
{
    public class GetComponentListQuery : IRequest<PagedComponentList>
    {
        public int KitId { get; set; }
    }
}
