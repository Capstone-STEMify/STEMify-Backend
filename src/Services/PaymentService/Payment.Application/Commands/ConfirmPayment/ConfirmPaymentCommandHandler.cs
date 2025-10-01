using MediatR;
using Microsoft.Extensions.Logging;
using Payment.Application.Common.Interfaces;
using Payment.Domain.Enums;

namespace Payment.Application.Commands.ConfirmPayment
{
    public class ConfirmPaymentCommandHandler : IRequestHandler<ConfirmPaymentCommand, ConfirmPaymentResult>
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly ILogger<ConfirmPaymentCommandHandler> _logger;

        public ConfirmPaymentCommandHandler(
            IPaymentRepository paymentRepository,
            ILogger<ConfirmPaymentCommandHandler> logger)
        {
            _paymentRepository = paymentRepository;
            _logger = logger;
        }

        public async Task<ConfirmPaymentResult> Handle(ConfirmPaymentCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var payment = await _paymentRepository.GetByIdAsync(request.PaymentId, cancellationToken);
                if (payment == null)
                {
                    return new ConfirmPaymentResult(false, "Payment not found");
                }

                if (payment.Status == PaymentStatus.Completed)
                {
                    _logger.LogWarning("Payment {PaymentId} already completed", request.PaymentId);
                    return new ConfirmPaymentResult(true);
                }

                // Update payment status
                payment.Status = PaymentStatus.Completed;
                payment.CompletedAt = DateTime.UtcNow;
                await _paymentRepository.UpdateAsync(payment, cancellationToken);

                // Update transaction
                var transaction = new Domain.Entities.PaymentTransaction
                {
                    Id = Guid.NewGuid(),
                    PaymentId = payment.Id,
                    ProviderTransactionId = request.ProviderTransactionId,
                    Amount = payment.Amount,
                    Currency = payment.Currency,
                    Status = PaymentStatus.Completed,
                    GatewayResponseCode = request.GatewayResponseCode,
                    RawResponse = request.RawResponse,
                    ProcessedAt = DateTime.UtcNow
                };
                await _paymentRepository.AddTransactionAsync(transaction, cancellationToken);

                _logger.LogInformation("Payment {PaymentId} confirmed successfully", request.PaymentId);

                // TODO: Publish PaymentCompletedEvent to RabbitMQ

                return new ConfirmPaymentResult(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error confirming payment {PaymentId}", request.PaymentId);
                return new ConfirmPaymentResult(false, $"Internal error: {ex.Message}");
            }
        }
    }
}
