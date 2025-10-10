using EventBus.Messages.Payment;
using MassTransit;
using MediatR;
using Order.Application.Common.Interfaces;
using Order.Application.Specifications;
using Order.Domain.Entities;
using Order.Domain.Enums;

namespace Order.Application.Commands.MarkPaidOrder
{
    public class MarkPaidOrderCommandHandler : IRequestHandler<MarkPaidOrderCommand>
    {
        private readonly IOrderUnitOfWork _orderUnitOfWork;
        private readonly IPublishEndpoint _publishEndpoint;

        public MarkPaidOrderCommandHandler(IOrderUnitOfWork orderUnitOfWork, IPublishEndpoint publishEndpoint)
        {
            _orderUnitOfWork = orderUnitOfWork;
            _publishEndpoint = publishEndpoint;
        }

        public async Task Handle(MarkPaidOrderCommand request, CancellationToken cancellationToken)
        {
            var spec = new OrderByIdSpecification(request.OrderId);

            var order = await _orderUnitOfWork.Orders.FirstOrDefaultAsync(spec, cancellationToken);

            if (order == null)
            {
                throw new KeyNotFoundException($"Order with ID {request.OrderId} not found.");
            }

            if (order.Status == OrderStatus.Completed || order.Status == OrderStatus.Confirmed)
            {
                return;
            }

            var previousStatus = order.Status;
            order.Status = OrderStatus.Completed;
            order.PaymentId = request.PaymentId;

            // Add status history
            order.OrderHistories.Add(new OrderHistory
            {
                OrderId = order.Id,
                OldStatus = previousStatus,
                NewStatus = OrderStatus.Completed,
                Notes = $"Payment completed with transaction {request.PaymentId}",
                ChangedById = "system"
            });

            await _orderUnitOfWork.Orders.UpdateAsync(order, cancellationToken);

            await _orderUnitOfWork.SaveChangesAsync();
            // Publish event
            await _publishEndpoint.Publish(new OrderPaidEvent
            {
                OrderId = order.Id,
                BuyerId = order.BuyerId,
                PaymentId = request.PaymentId,
                Amount = order.Amount,
                OrderNumber = order.OrderNumber,
                CompletedAt = DateTime.UtcNow
            }, cancellationToken);
        }
    }
}
