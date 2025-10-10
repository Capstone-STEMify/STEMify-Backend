using EventBus.Messages.Payment;
using MassTransit;
using MediatR;
using Order.Application.Common.Interfaces;
using Order.Application.Specifications;
using Order.Domain.Entities;
using Order.Domain.Enums;

namespace Order.Application.Commands.CancelOrder
{
    public class CancelOrderCommandHandler : IRequestHandler<CancelOrderCommand>
    {
        private readonly IOrderUnitOfWork _orderUnitOfWork;
        private readonly IPublishEndpoint _publishEndpoint;

        public CancelOrderCommandHandler(IOrderUnitOfWork orderUnitOfWork, IPublishEndpoint publishEndpoint)
        {
            _orderUnitOfWork = orderUnitOfWork;
            _publishEndpoint = publishEndpoint;
        }

        public async Task Handle(CancelOrderCommand request, CancellationToken cancellationToken)
        {
            var spec = new OrderByIdSpecification(request.OrderId);

            var order = await _orderUnitOfWork.Orders.FirstOrDefaultAsync(spec, cancellationToken);

            if (order == null)
            {
                throw new KeyNotFoundException($"Order with ID {request.OrderId} not found.");
            }

            if (order.Status == OrderStatus.Canceled)
            {
                return;
            }

            if (order.Status == OrderStatus.Completed || order.Status == OrderStatus.Confirmed)
            {
                throw new InvalidOperationException("Cannot cancel a paid order. Refund required.");
            }

            var previousStatus = order.Status;
            order.Status = OrderStatus.Canceled;
            order.Notes = request.reason;

            // Add status history
            order.OrderHistories.Add(new OrderHistory
            {
                OrderId = order.Id,
                OldStatus = previousStatus,
                NewStatus = OrderStatus.PaymentFailed,
                Notes = $"Payment failed: {request.reason}",
                ChangedById = "system"
            });

            await _orderUnitOfWork.Orders.UpdateAsync(order, cancellationToken);

            await _orderUnitOfWork.SaveChangesAsync();
            // Publish event
            await _publishEndpoint.Publish(new OrderCancelledEvent
            {
                OrderId = order.Id,
                BuyerId = order.BuyerId,
                Reason = request.reason,
                OrderNumber = order.OrderNumber,
            }, cancellationToken);
        }
    }
}
