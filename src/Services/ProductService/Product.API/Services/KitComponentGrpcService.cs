using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using MediatR;
using Product.Application.Features.KitComponents.Commands;
using Shared.Protos.Product;

namespace Product.API.Services
{
    public class KitComponentGrpcService : GrpcKitComponentService.GrpcKitComponentServiceBase
    {
        private readonly IMediator _mediator;
        public KitComponentGrpcService(IMediator mediator)
        {
            _mediator = mediator;
        }
        public override async Task<KitComponentResponse> CreateKitComponent
            (CreateKitComponentRequest request, ServerCallContext context)
        {
            var command = new CreateKitComponentCommand
            {
                KitId = request.KitId,
                ComponentId = request.ComponentId,
                Quantity = request.Quantity,
                IsMainComponent = request.IsMainComponent
            };
            var result = await _mediator.Send(command);
            return result;
        }

        public override async Task<Empty> DeleteKitComponent
            (DeleteKitComponentRequest request, ServerCallContext context)
        {
            var command = new DeleteKitComponentCommand
            {
                Id = request.Id
            };
            await _mediator.Send(command);
            return new Empty();
        }

        public override async Task<KitComponentResponse> UpdateKitComponent
            (UpdateKitComponentRequest request, ServerCallContext context)
        {
            var query = new UpdateKitComponentCommand
            {
                Id = request.Id,
                Quantity = request.Quantity,
                IsMainComponent = request.IsMainComponent
            };
            var result = await _mediator.Send(query);
            return result;
        }
        

    }
}
