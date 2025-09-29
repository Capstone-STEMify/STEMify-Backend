using MediatR;
using Product.Application.Features.EducationalProducts.Commands.CreateEducationalProduct;
using Shared.Protos.Product;

namespace Product.API.Services
{
    public class EducationalProductGrpcService : GrpcEducationalProduct.GrpcEducationalProductBase
    {
        private readonly IMediator _mediator;
        public EducationalProductGrpcService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public override async Task<GrpcEducationalProductResponse> CreateEducationalProduct(
            CreateEducationalProductRequest request,
            Grpc.Core.ServerCallContext context
        )
        {
            var command = new CreateEducationalProductCommand
            {
                CreatedByUserId = request.CreatedByUserId,
                ResourceId = request.ResourceId,
                ResourceType = (Domain.Enums.ResourceType)request.ResourceType,
                Price = request.Price,
            };
            var result = await _mediator.Send(command);
            return result;
        }
    }
}
