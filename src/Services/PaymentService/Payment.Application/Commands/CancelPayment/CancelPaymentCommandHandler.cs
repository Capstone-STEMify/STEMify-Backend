using EventBus.Messages.Payment;
using MassTransit;
using MediatR;
using Payment.Application.Common.Interfaces;
using Payment.Application.Specifications;
using Payment.Domain.Enums;

namespace Payment.Application.Commands.CancelPayment
{
    public class CancelPaymentCommandHandler : IRequestHandler<CancelPaymentCommand>
    {
        private readonly IPaymentUnitOfWork _paymentUnitOfWork;
        private readonly IPublishEndpoint _publishEndpoint;

        public CancelPaymentCommandHandler(IPaymentUnitOfWork paymentUnitOfWork, IPublishEndpoint publishEndpoint)
        {
            _paymentUnitOfWork = paymentUnitOfWork;
            _publishEndpoint = publishEndpoint;
        }

        public async Task Handle(CancelPaymentCommand request, CancellationToken cancellationToken)
        {
            var spec = new PaymentByIdSpecification(request.PaymentId);

            var payment = await _paymentUnitOfWork.Payments.FirstOrDefaultAsync(spec, cancellationToken);

            if (payment == null)
            {
                throw new KeyNotFoundException($"Payment with ID {request.PaymentId} not found.");
            }

            if (payment.Status == PaymentStatus.Cancelled)
            {
                return;
            }

            if (payment.Status == PaymentStatus.Completed)
            {
                throw new InvalidOperationException("Cannot cancel a paid payment. Refund required.");
            }

            var previousStatus = payment.Status;
            payment.Status = PaymentStatus.Cancelled;

            await _paymentUnitOfWork.Payments.UpdateAsync(payment, cancellationToken);

            await _paymentUnitOfWork.SaveChangesAsync();
            // Publish event
            await _publishEndpoint.Publish(new PaymentCancelledEvent
            {
                PaymentId = payment.Id,
                BuyerId = payment.BuyerId,
                CancelledAt = DateTime.UtcNow,
                OrderId = payment.OrderId,
                PaymentProvider = payment.Provider.ToString(),
            }, cancellationToken);
        }
    }
}
