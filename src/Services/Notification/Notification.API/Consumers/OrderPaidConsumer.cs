using EventBus.Messages.Payment;
using MassTransit;
using MediatR;
using Notification.Application.Commands;

namespace Notification.API.Consumers
{
    public class OrderPaidConsumer : IConsumer<OrderPaidEvent>
    {
        private readonly IMediator _mediator;
        private readonly ILogger<OrderPaidConsumer> _logger;

        public OrderPaidConsumer(IMediator mediator, ILogger<OrderPaidConsumer> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<OrderPaidEvent> context)
        {
            var message = context.Message;

            _logger.LogInformation(
                "OrderPaidConsumer: Consuming OrderPaidEvent for OrderId={OrderId}, OrderNumber={OrderNumber}, PaymentId={PaymentId}",
                message.OrderId,
                message.OrderNumber,
                message.PaymentId
            );

            var command = new CreateNotificationCommand
            {
                Title = "Order Paid",
                UserId = message.BuyerId.ToString(),
                Message = $"Your order {message.OrderNumber} (Id: {message.OrderId}) has been paid successfully. Amount: {message.Amount:C}. Paid at: {message.CompletedAt:O}",
                ClickUrl = $"/orders/{message.OrderId}"
            };

            await _mediator.Send(command);
        }
    }
}