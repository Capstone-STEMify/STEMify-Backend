using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using MediatR;
using Product.Application.Features.Component.Commands;
using Product.Application.Features.InventoryReservation.Commands;
using Product.Application.Features.InventoryReservation.Queries;
using Shared.Protos.Product;

namespace Product.API.Services
{
    public class InventoryReservationGrpcService : InventoryService.InventoryServiceBase
    {
        private readonly IMediator _mediator;

        public InventoryReservationGrpcService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public override async Task<ReserveInventoryResponse> Reserve(
            ReserveInventoryRequest request,
            ServerCallContext context)
        {
            var command = new ReserveInventoryCommand(
                request.OrderId,
                request.Items.Select(i => new ReserveInventoryItemDto(i.ProductId, i.Quantity)).ToList(),
                request.TtlSeconds
            );

            var result = await _mediator.Send(command, context.CancellationToken);

            // Map to proto response
            var response = new ReserveInventoryResponse
            {
                Reserved = result.Reserved,
                Message = result.Message ?? string.Empty
            };
            if (result.ReservationId.HasValue)
            {
                response.ReservationId = result.ReservationId.Value;
            }
            return response;
        }

        public override async Task<Empty> ConfirmReservation(
            ConfirmReservationRequest request,
            ServerCallContext context)
        {
            var command = new ConfirmReservationCommand(request.OrderId);
            await _mediator.Send(command, context.CancellationToken);
            return new Empty();
        }

        public override async Task<Empty> ReleaseReservation(
            ReleaseReservationRequest request,
            ServerCallContext context)
        {
            var command = new ReleaseReservationCommand(request.OrderId);
            await _mediator.Send(command, context.CancellationToken);
            return new Empty();
        }

        public override async Task<ReserveInventoryDetail> GetReservation(
            GetReservationRequest request,
            ServerCallContext context)
        {
            var query = new GetReservationQuery
            {
                OrderId = request.OrderId,
                IsExpired = request.IsExpired
            };
            return await _mediator.Send(query, context.CancellationToken);
        }
    }
}