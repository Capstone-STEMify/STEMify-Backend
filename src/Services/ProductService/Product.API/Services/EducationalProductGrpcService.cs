using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using MediatR;
using Product.Application.Features.EducationalProducts.Commands.CreateEducationalProduct;
using Product.Application.Features.EducationalProducts.Commands.DeleteKitProduct;
using Product.Application.Features.EducationalProducts.Commands.UpdateEducationalProduct;
using Product.Application.Features.EducationalProducts.Queries.GetEducationalProductById;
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
            ServerCallContext context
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

        public override async Task<GrpcEducationalProductResponse> GetEducationalProductById(
            GetEducationalProductRequest request,
            ServerCallContext context
        )
        {
            var query = new GetEducationalProductByIdQuery
            {
                Id = request.Id
            };
            var result = await _mediator.Send(query);
            return result;
        }

        public async override Task<GrpcEducationalProductResponse> UpdateEducationalProduct(UpdateEducationalProductRequest request, ServerCallContext context)
        {
            var query = new UpdateEducationalProductCommand
            {
                Id = request.Id,
                Price = request.Price,
                Status = request.Status
            };
            var result = await _mediator.Send(query);
            return result;
        }

        public override async Task<Empty> DeleteEducationalProduct(DeleteEducationalProductRequest request, ServerCallContext context)
        {
            var query = new DeleteEducationalProductCommand
            {
                Id = request.Id
            };
            await _mediator.Send(query);
            return new Empty();
        }
    }
}
