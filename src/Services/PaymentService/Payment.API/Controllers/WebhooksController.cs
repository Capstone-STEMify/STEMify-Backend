using MediatR;
using Microsoft.AspNetCore.Mvc;
using Payment.Application.Commands.ConfirmPayment;
using Payment.Application.Common.Interfaces;
using Payment.Domain.Enums;
using System.Text.Json;

namespace Payment.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WebhooksController : ControllerBase
    {
        private readonly ILogger<WebhooksController> _logger;
        private readonly IEnumerable<IPaymentGateway> _paymentGateways;
        private readonly IPaymentRepository _paymentRepository;
        private readonly IMediator _mediator;

        public WebhooksController(
            ILogger<WebhooksController> logger,
            IEnumerable<IPaymentGateway> paymentGateways,
            IPaymentRepository paymentRepository,
            IMediator mediator)
        {
            _logger = logger;
            _paymentGateways = paymentGateways;
            _paymentRepository = paymentRepository;
            _mediator = mediator;
        }

        /// <summary>
        /// PayOS webhook endpoint
        /// </summary>
        [HttpPost("payos")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> PayOSWebhook()
        {
            try
            {
                _logger.LogInformation("Received PayOS webhook");

                // Read raw body
                using var reader = new StreamReader(Request.Body);
                var payload = await reader.ReadToEndAsync();

                _logger.LogDebug("PayOS webhook payload: {Payload}", payload);

                // Get PayOS gateway
                var payOSGateway = _paymentGateways.FirstOrDefault(g => g.Provider == PaymentProvider.PayOS);
                if (payOSGateway == null)
                {
                    _logger.LogError("PayOS gateway not found");
                    return BadRequest(new { error = "PayOS gateway not configured" });
                }

                // Verify webhook signature
                var signatureHeader = Request.Headers["x-payos-signature"].FirstOrDefault();
                if (string.IsNullOrEmpty(signatureHeader))
                {
                    _logger.LogWarning("PayOS webhook signature missing");
                    return BadRequest(new { error = "Signature missing" });
                }

                var isValid = await payOSGateway.VerifyWebhookSignatureAsync(signatureHeader, payload);
                if (!isValid)
                {
                    _logger.LogWarning("PayOS webhook signature verification failed");
                    return BadRequest(new { error = "Invalid signature" });
                }

                // Parse webhook data
                var webhookData = JsonSerializer.Deserialize<PayOSWebhookData>(payload);
                if (webhookData == null || webhookData.data == null)
                {
                    return BadRequest(new { error = "Invalid payload" });
                }

                var orderCode = webhookData.data.orderCode?.ToString() ?? string.Empty;

                _logger.LogInformation(
                    "PayOS webhook verified. OrderCode: {OrderCode}, Status: {Status}",
                    orderCode,
                    webhookData.data.status
                );

                // Find payment by provider transaction ID
                // Note: Need to add a method to find by provider transaction ID
                // For now, we'll log and return success

                // TODO: Find payment and confirm it
                // var payment = await _paymentRepository.GetByProviderTransactionIdAsync(orderCode);
                // if (payment != null && webhookData.data.status == "PAID")
                // {
                //     await _mediator.Send(new ConfirmPaymentCommand
                //     {
                //         PaymentId = payment.Id,
                //         ProviderTransactionId = orderCode,
                //         GatewayResponseCode = webhookData.code,
                //         RawResponse = payload
                //     });
                // }

                return Ok(new { success = true, message = "Webhook processed" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing PayOS webhook");
                return StatusCode(500, new { error = "Internal server error" });
            }
        }

        /// <summary>
        /// Stripe webhook endpoint
        /// </summary>
        [HttpPost("stripe")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> StripeWebhook([FromBody] object payload)
        {
            _logger.LogInformation("Received Stripe webhook");

            // TODO: Implement Stripe webhook handling
            // 1. Verify webhook signature (use Stripe-Signature header)
            // 2. Parse payload
            // 3. Handle different event types
            // 4. Update payment status
            // 5. Publish events

            await Task.CompletedTask;
            return Ok(new { message = "Webhook received" });
        }

        ///// <summary>
        ///// VNPay webhook endpoint 
        ///// </summary>
        //[HttpPost("vnpay")]
        //[ProducesResponseType(StatusCodes.Status200OK)]
        //public async Task<IActionResult> VNPayWebhook([FromQuery] string vnp_TxnRef)
        //{
        //    _logger.LogInformation("Received VNPay webhook for transaction: {TxnRef}", vnp_TxnRef);

        //    // TODO: Implement VNPay webhook handling

        //    await Task.CompletedTask;
        //    return Ok(new { message = "Webhook received" });
        //}
    }
}
