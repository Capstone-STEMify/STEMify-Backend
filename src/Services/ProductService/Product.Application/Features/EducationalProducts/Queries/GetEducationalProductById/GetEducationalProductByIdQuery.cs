using MediatR;
using Shared.Protos.Product;

namespace Product.Application.Features.EducationalProducts.Queries.GetEducationalProductById
{
    public class GetEducationalProductByIdQuery : IRequest<GrpcEducationalProductResponse>
    {
        public int Id { get; set; }
    }
}
