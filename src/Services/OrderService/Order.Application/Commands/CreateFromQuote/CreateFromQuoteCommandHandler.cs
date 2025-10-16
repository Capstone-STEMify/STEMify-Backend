using EventBus.Messages.Payment;
using MassTransit;
using MediatR;
using Order.Application.Commands.CreateOrder;
using Order.Application.Common.Interfaces;
using Order.Application.Common.Interfaces.Grpc;
using Order.Domain.Entities;
using Order.Domain.Enums;

namespace Order.Application.Commands.CreateFromQuote
{
    public class CreateFromQuoteCommandHandler : IRequestHandler<CreateFromQuoteCommand, CreateOrderResponse>
    {
        private readonly IOrderUnitOfWork _orderUnitOfWork;
        private readonly IPublishEndpoint _publishEndpoint;
        private readonly IGrpcCartClient _grpcCartClient;

        public CreateFromQuoteCommandHandler(IOrderUnitOfWork orderUnitOfWork, IPublishEndpoint publishEndpoint, IGrpcCartClient grpcCartClient)
        {
            _orderUnitOfWork = orderUnitOfWork;
            _publishEndpoint = publishEndpoint;
            _grpcCartClient = grpcCartClient;
        }

        public async Task<CreateOrderResponse> Handle(CreateFromQuoteCommand request, CancellationToken cancellationToken)
        {
            var cart = await _grpcCartClient.GetCartByUserIdAsync(request.UserId);
            if (cart == null || cart.Items.Count == 0)
            {
                throw new InvalidOperationException("Cart is empty");
            }
            var order = new Order.Domain.Entities.Order
            {
                BuyerId = Guid.Parse(request.UserId),
                OrderNumber = GenerateOrderNumber(),
                Status = OrderStatus.Pending,
                Amount = cart.Items.Sum(i => (decimal)i.UnitPrice * (decimal)i.Quantity),
                OrderItems = cart.Items.Select(i => new OrderItem
                {
                    ProductId = i.ProductId,
                    ProductName = i.Name,
                    Quantity = i.Quantity,
                    Amount = (decimal)i.UnitPrice
                }).ToList()
            };

            order.OrderHistories.Add(new OrderHistory
            {
                OldStatus = OrderStatus.Pending,
                NewStatus = OrderStatus.Pending,
                Notes = "Order created from quote",
                ChangedById = "system"
            });

            await _orderUnitOfWork.Orders.AddAsync(order);
            await _orderUnitOfWork.SaveChangesAsync();
            // Publish event to initiate payment process
            //var paymentRequest = new OrderCreatedEvent
            //{
            //    OrderId = order.Id,
            //    BuyerId = Guid.Parse(request.UserId),
            //    TotalAmount = order.Amount,
            //};
            //await _publishEndpoint.Publish(paymentRequest, cancellationToken);
            return new CreateOrderResponse(
                order.Id,
                order.OrderNumber,
                order.PaymentId,
                null,
                order.Status
            );
        }

        private static string GenerateOrderNumber()
        {
            return $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpper()}";
        }
    }
}
