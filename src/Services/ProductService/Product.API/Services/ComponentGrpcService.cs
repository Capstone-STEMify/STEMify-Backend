using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using MediatR;
using Product.Application.Features.Component.Commands;
using Product.Application.Features.Component.Queries;
using Shared.Protos.Product;

namespace Product.API.Services
{
    public class ComponentGrpcService : ComponentService.ComponentServiceBase
    {
        private readonly IMediator _mediator;

        public ComponentGrpcService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public override async Task<ComponentResponse> CreateComponent(
            CreateComponentRequest request,
            ServerCallContext context
        )
        {
            var command = new CreateComponentCommand
            {
                KitId = request.KitId,
                ImageBytes = request.Image?.ToByteArray(),
                Name = request.Name,
                Description = request.Description,
                IsMainComponent = request.IsMainComponent,
                Quantity = request.Quantity,
            };

            var result = await _mediator.Send(command);
            return result;
        }

        public override async Task<ComponentResponse> UpdateComponent(
            UpdateComponentRequest request,
            ServerCallContext context
        )
        {
            var command = new UpdateComponentCommand
            {
                Id = request.Id,
                Name = request.Name,
                Description = request.Description,
                IsMainComponent = request.IsMainComponent,
                ImageBytes = request.Image?.ToByteArray(),
                Quantity = request.Quantity,
            };

            var result = await _mediator.Send(command);
            return result;
        }

        public override async Task<Empty> DeleteComponent(
            DeleteComponentRequest request,
            ServerCallContext context
        )
        {
            var command = new DeleteComponentCommand { Id = request.Id };
            await _mediator.Send(command);

            return new Empty();
        }


        public override async Task<PagedComponentList> QueryComponents(
            QueryComponentsRequest request,
            ServerCallContext context
        )
        {
            var query = new GetComponentListQuery
            {
                KitId = request.KitId,
            };
            var result = await _mediator.Send(query);
            return result;
        }
    }
}
