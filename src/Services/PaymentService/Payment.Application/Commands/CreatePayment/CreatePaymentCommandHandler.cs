using MediatR;
using Microsoft.Extensions.Logging;
using Payment.Application.Common.Interfaces;
using Payment.Domain.Enums;
using System.Text.Json;

namespace Payment.Application.Commands.CreatePayment
{
    public class CreatePaymentCommandHandler : IRequestHandler<CreatePaymentCommand, CreatePaymentResult>
    {
        private readonly IPaymentUnitOfWork _unitOfWork;
        private readonly IPaymentGatewayFactory _gatewayFactory;
        private readonly ILogger<CreatePaymentCommandHandler> _logger;

        public CreatePaymentCommandHandler(
            IPaymentUnitOfWork paymentRepository,
            IPaymentGatewayFactory gatewayFactory,
            ILogger<CreatePaymentCommandHandler> logger)
        {
            _unitOfWork = paymentRepository;
            _gatewayFactory = gatewayFactory;
            _logger = logger;
        }

        public async Task<CreatePaymentResult> Handle(CreatePaymentCommand request, CancellationToken cancellationToken)
        {
            try
            {
                // Check if payment already exists for this order
                var existingPayment = await _unitOfWork.Payments.GetByOrderIdAsync(request.OrderId, cancellationToken);
                if (existingPayment != null && existingPayment.Status == PaymentStatus.Completed)
                {
                    return new CreatePaymentResult(false, null, null, "Payment already completed for this order");
                }

                // Select payment gateway
                var gateway = _gatewayFactory.Get(request.Provider);

                // Create payment entity
                var payment = new Domain.Entities.Payment
                {
                    OrderId = request.OrderId,
                    BuyerId = request.BuyerId,
                    OrderNumber = request.OrderNumber,
                    Amount = request.Amount,
                    Currency = request.Currency,
                    Provider = request.Provider,
                    Method = request.Method,
                    ReturnUrl = request.ReturnUrl,
                    CancelUrl = request.CancelUrl,
                    Status = PaymentStatus.Pending,
                    Metadata = request.Metadata != null ? JsonSerializer.Serialize(request.Metadata) : null
                };

                // Call payment gateway
                var gatewayRequest = new CreatePaymentRequest(
                    request.BuyerId,
                    request.OrderId,
                    request.OrderNumber,
                    request.Amount,
                    request.Currency,
                    request.ReturnUrl,
                    request.CancelUrl,
                    request.Metadata
                );

                var gatewayResult = await gateway.CreatePaymentAsync(gatewayRequest, cancellationToken);

                // Update payment with gateway response
                payment.PaymentUrl = gatewayResult.PaymentUrl;
                payment.ExpiresAt = gatewayResult.ExpiresAt;
                payment.Status = gatewayResult.Status;
                payment.ErrorMessage = gatewayResult.ErrorMessage;
                payment.SessionId = gatewayResult.TransactionId;

                // Save payment
                await _unitOfWork.Payments.AddAsync(payment, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                // Create transaction record
                if (gatewayResult.TransactionId != null)
                {
                    var transaction = new Domain.Entities.PaymentTransaction
                    {
                        PaymentId = payment.Id,
                        ProviderTransactionId = gatewayResult.TransactionId,
                        Amount = request.Amount,
                        Currency = request.Currency,
                        Status = gatewayResult.Status
                    };
                    await _unitOfWork.Payments.AddTransactionAsync(transaction, cancellationToken);
                }

                _logger.LogInformation("Payment created successfully. PaymentId: {PaymentId}, OrderId: {OrderId}",
                    payment.Id, request.OrderId);

                return new CreatePaymentResult(
                    gatewayResult.Success,
                    payment.Id,
                    payment.PaymentUrl,
                    gatewayResult.ErrorMessage
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating payment for OrderId: {OrderId}", request.OrderId);
                return new CreatePaymentResult(false, null, null, $"Internal error: {ex.Message}");
            }
        }
    }
}
