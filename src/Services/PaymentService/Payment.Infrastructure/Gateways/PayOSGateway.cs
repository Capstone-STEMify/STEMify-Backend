using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Net.payOS;
using Net.payOS.Types;
using Payment.Application.Common.Interfaces;
using Payment.Domain.Enums;
using Payment.Infrastructure.Gateways.Settings;

namespace Payment.Infrastructure.Gateways
{
    public class PayOSGateway : IPaymentGateway
    {
        private readonly PayOS _payOS;
        private readonly PayOSSettings _settings;
        private readonly ILogger<PayOSGateway> _logger;

        public PaymentProvider Provider => PaymentProvider.PayOS;

        public PayOSGateway(
            IOptions<PayOSSettings> settings,
            ILogger<PayOSGateway> logger)
        {
            _settings = settings.Value;
            _logger = logger;

            // Initialize PayOS client
            _payOS = new PayOS(
                _settings.ClientId,
                _settings.ApiKey,
                _settings.ChecksumKey
            );
        }

        public async Task<PaymentGatewayResult> CreatePaymentAsync(
            CreatePaymentRequest request,
            CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Creating PayOS payment for order: {OrderNumber}", request.OrderNumber);

                // Calculate expiration time (15 minutes from now)
                var expiresAt = DateTime.UtcNow.AddMinutes(15);
                var expiredAtUnix = ((DateTimeOffset)expiresAt).ToUnixTimeSeconds();

                // Create PayOS payment data
                var paymentData = new PaymentData(
                    orderCode: GenerateOrderCode(),
                    amount: (int)request.Amount, // PayOS requires integer amount
                    description: $"Payment for order {request.OrderNumber}",
                    items: new List<ItemData>
                    {
                        new ItemData(request.OrderNumber, 1, (int)request.Amount)
                    },
                    cancelUrl: request.CancelUrl,
                    returnUrl: request.ReturnUrl,
                    expiredAt: (int)expiredAtUnix
                );

                // Call PayOS API to create payment link
                var createPaymentResult = await _payOS.createPaymentLink(paymentData);

                _logger.LogInformation(
                    "PayOS payment created successfully. CheckoutUrl: {CheckoutUrl}",
                    createPaymentResult.checkoutUrl
                );

                return new PaymentGatewayResult(
                    Success: true,
                    TransactionId: createPaymentResult.orderCode.ToString(),
                    PaymentUrl: createPaymentResult.checkoutUrl,
                    Status: PaymentStatus.Pending,
                    ErrorMessage: null,
                    ExpiresAt: expiresAt
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating PayOS payment for order: {OrderNumber}", request.OrderNumber);
                return new PaymentGatewayResult(
                    Success: false,
                    TransactionId: null,
                    PaymentUrl: null,
                    Status: PaymentStatus.Failed,
                    ErrorMessage: ex.Message
                );
            }
        }

        public async Task<PaymentGatewayResult> GetPaymentStatusAsync(
            string providerTransactionId,
            CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Getting PayOS payment status for transaction: {TransactionId}", providerTransactionId);

                if (!long.TryParse(providerTransactionId, out var orderCode))
                {
                    return new PaymentGatewayResult(
                        Success: false,
                        TransactionId: providerTransactionId,
                        PaymentUrl: null,
                        Status: PaymentStatus.Failed,
                        ErrorMessage: "Invalid transaction ID format"
                    );
                }

                var paymentInfo = await _payOS.getPaymentLinkInformation(orderCode);

                var status = MapPayOSStatusToPaymentStatus(paymentInfo.status);

                return new PaymentGatewayResult(
                    Success: true,
                    TransactionId: providerTransactionId,
                    PaymentUrl: null,
                    Status: status,
                    ErrorMessage: null
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting PayOS payment status for transaction: {TransactionId}", providerTransactionId);
                return new PaymentGatewayResult(
                    Success: false,
                    TransactionId: providerTransactionId,
                    PaymentUrl: null,
                    Status: PaymentStatus.Failed,
                    ErrorMessage: ex.Message
                );
            }
        }

        public async Task<RefundResult> RefundPaymentAsync(
            RefundRequest request,
            CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Processing PayOS refund for transaction: {TransactionId}", request.ProviderTransactionId);

                // PayOS refund API (if supported in SDK version)
                // Note: Check PayOS SDK documentation for refund support
                // For now, return not implemented

                _logger.LogWarning("PayOS refund not yet implemented");

                return new RefundResult(
                    Success: false,
                    RefundId: null,
                    Status: RefundStatus.Failed,
                    ErrorMessage: "Refund functionality not yet implemented for PayOS"
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing PayOS refund for transaction: {TransactionId}", request.ProviderTransactionId);
                return new RefundResult(
                    Success: false,
                    RefundId: null,
                    Status: RefundStatus.Failed,
                    ErrorMessage: ex.Message
                );
            }
        }

        public Task<bool> VerifyWebhookSignatureAsync(string signature, string payload)
        {
            try
            {
                // PayOS webhook verification using checksum
                // For now, we'll use a simple verification approach
                // PayOS will send signature in header which needs to be validated

                // TODO: Implement proper HMAC-SHA256 signature verification
                // using _settings.ChecksumKey

                // For development, accept all webhooks
                _logger.LogWarning("PayOS webhook signature verification not fully implemented - accepting webhook");
                return Task.FromResult(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "PayOS webhook signature verification failed");
                return Task.FromResult(false);
            }
        }

        // Helper methods

        private static long GenerateOrderCode()
        {
            // Generate a unique order code (timestamp-based)
            return DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        }

        private static PaymentStatus MapPayOSStatusToPaymentStatus(string payOSStatus)
        {
            return payOSStatus?.ToUpper() switch
            {
                "PENDING" => PaymentStatus.Pending,
                "PROCESSING" => PaymentStatus.Processing,
                "PAID" => PaymentStatus.Completed,
                "CANCELLED" => PaymentStatus.Cancelled,
                "EXPIRED" => PaymentStatus.Expired,
                _ => PaymentStatus.Failed
            };
        }
    }
}
