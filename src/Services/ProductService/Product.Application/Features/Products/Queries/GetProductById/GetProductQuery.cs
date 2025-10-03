using MediatR;
using Shared.Protos.Product;

namespace Product.Application.Features.Products.Queries.GetProductById
{
    public class GetProductQuery : IRequest<ProductResponse>
    {
        public int Id { get; set; }
    }
}
