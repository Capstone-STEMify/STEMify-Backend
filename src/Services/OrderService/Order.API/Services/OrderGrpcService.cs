using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using MediatR;
using Order.Application.Commands.CancelOrder;
using Order.Application.Commands.CreateFromQuote;
using Order.Application.Commands.MarkOrderFailed;
using Order.Application.Commands.MarkPaidOrder;
using Order.Application.Queries.GetOrder;
using Shared.Protos.Order;

namespace Order.API.Services
{
    public class OrderGrpcService : OrderService.OrderServiceBase
    {
        private readonly IMediator _mediator;

        public OrderGrpcService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public override async Task<CreateOrderResponse> CreateOrder(CreateOrderRequest request, ServerCallContext context)
        {
            var command = new CreateFromQuoteCommand
            {
                QuoteId = request.QuoteId,
                CartId = request.CartId,
                UserId = request.UserId
            };

            var result = await _mediator.Send(command, context.CancellationToken);

            return new CreateOrderResponse
            {
                OrderId = result.OrderId
            };
        }

        public override async Task<Empty> MarkPaid(Shared.Protos.Order.MarkOrderPaidRequest request, ServerCallContext context)
        {
            var command = new MarkPaidOrderCommand
            {
                OrderId = request.OrderId,
                PaymentId = request.TransactionId
            };

            await _mediator.Send(command, context.CancellationToken);

            return new Empty();
        }

        public override async Task<Empty> MarkPaymentFailed(Shared.Protos.Order.MarkOrderPaymentFailedRequest request, ServerCallContext context)
        {
            var command = new MarkOrderFailedCommand
            {
                OrderId = request.OrderId,
                reason = request.Reason
            };

            await _mediator.Send(command, context.CancellationToken);

            return new Empty();
        }

        public override async Task<Empty> CancelOrder(CancelOrderRequest request, ServerCallContext context)
        {
            var command = new CancelOrderCommand
            {
                OrderId = request.OrderId,
                reason = request.Reason
            };

            await _mediator.Send(command, context.CancellationToken);

            return new Empty();
        }

        public override async Task<OrderResponse> GetOrder(GetOrderRequest request, ServerCallContext context)
        {
            var query = new GetOrderQuery
            {
                OrderId = request.OrderId,
            };

            return await _mediator.Send(query, context.CancellationToken);
        }
    }
}