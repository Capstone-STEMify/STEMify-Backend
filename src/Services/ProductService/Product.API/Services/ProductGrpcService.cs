using Grpc.Core;
using MediatR;
using Product.Application.Features.Products.Queries.GetProductById;
using Shared.Protos.Product;

namespace Product.API.Services
{
    public class ProductGrpcService : ProductService.ProductServiceBase
    {
        private readonly IMediator _mediator;

        public ProductGrpcService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public override async Task<ProductResponse> GetProduct(
            GetProductRequest request,
            ServerCallContext context
        )
        {
            var query = new GetProductQuery
            {
                Id = request.Id,
            };

            var result = await _mediator.Send(query);
            return result;
        }
    }
}
