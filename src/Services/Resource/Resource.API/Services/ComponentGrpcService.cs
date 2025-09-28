using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using MediatR;
using Resource.Application.Commands.Component;
using Resource.Application.Queries.Component;
using Shared.Protos.Resource;

namespace Resource.API.Services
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
            try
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
            catch (Exception ex)
            {
                throw new RpcException(
                    new Status(StatusCode.Internal, $"CreateComponent failed: {ex.Message}")
                );
            }
        }

        public override async Task<ComponentResponse> GetComponent(
            GetComponentRequest request,
            ServerCallContext context
        )
        {
            try
            {
                var query = new GetComponentByIdQuery(request.Id);
                var result = await _mediator.Send(query);

                if (result == null)
                    throw new RpcException(
                        new Status(StatusCode.NotFound, $"Component with ID {request.Id} not found.")
                    );

                return result;
            }
            catch (Exception ex)
            {
                throw new RpcException(
                    new Status(StatusCode.Internal, $"GetComponent failed: {ex.Message}")
                );
            }
        }

        public override async Task<ComponentResponse> UpdateComponent(
            UpdateComponentRequest request,
            ServerCallContext context
        )
        {
            try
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
            catch (Exception ex)
            {
                throw new RpcException(
                    new Status(StatusCode.Internal, $"UpdateComponent failed: {ex.Message}")
                );
            }
        }

        public override async Task<Empty> DeleteComponent(
            DeleteComponentRequest request,
            ServerCallContext context
        )
        {
            try
            {
                var command = new DeleteComponentCommand { Id = request.Id };
                await _mediator.Send(command);

                return new Empty();
            }
            catch (Exception ex)
            {
                throw new RpcException(
                    new Status(StatusCode.Internal, $"DeleteComponent failed: {ex.Message}")
                );
            }
        }

        public override async Task<ComponentList> ListComponents(Empty request, ServerCallContext context)
        {
            try
            {
                var result = await _mediator.Send(new GetComponentListQuery());

                return result;
            }
            catch (Exception ex)
            {
                throw new RpcException(
                    new Status(StatusCode.Internal, $"ListComponents failed: {ex.Message}")
                );
            }
        }

        public override async Task<PagedComponentList> QueryComponents(
            QueryComponentsRequest request,
            ServerCallContext context
        )
        {
            try
            {
                var query = new QueryComponentsQuery
                {
                    Search = request.Search,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize,
                    OrderBy = request.OrderBy,
                    KitId = request.KitId,
                    IsMainComponent = request.IsMainComponent,
                };
                var result = await _mediator.Send(query);
                return result;
            }
            catch (Exception ex)
            {
                throw new RpcException(
                    new Status(StatusCode.Internal, $"QueryComponents failed: {ex.Message}")
                );
            }
        }
    }
}
