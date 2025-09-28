using MediatR;
using Shared.Protos.Product;

namespace Product.Application.Features.EducationalProducts.Commands.CreateEducationalProduct
{
    public class CreateEducationalProductCommand : IRequest<GrpcEducationalProductResponse>
    {
        public Guid CreatedByUserId { get; set; }
        public int ResourceId { get; set; }
        public Domain.Enums.ResourceType ResourceType { get; set; }
        public decimal Price { get; set; }
    }
}
