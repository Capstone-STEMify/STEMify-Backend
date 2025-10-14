using EventBus.Messages.Payment;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Payment.Application.Common.Interfaces;
using Payment.Application.Common.Interfaces.Stripe;
using Payment.Application.Models;
using Payment.Application.Specifications;
using Stripe;
using Stripe.Checkout;

namespace Payment.Infrastructure.Gateways
{
    public class StripeWebhookService : IWebhookService
    {
        private readonly IPaymentUnitOfWork _unitOfWork;
        private readonly ILogger<StripeWebhookService> _logger;
        private readonly IConfiguration _configuration;
        private readonly IPublishEndpoint _publishEndpoint;

        public StripeWebhookService(
            IPaymentUnitOfWork unitOfWork,
            IConfiguration configuration,
            IPublishEndpoint publishEndpoint,
            ILogger<StripeWebhookService> logger)
        {
            _unitOfWork = unitOfWork;
            _configuration = configuration;
            _logger = logger;
            _publishEndpoint = publishEndpoint;
        }

        public async Task<WebhookProcessResult> HandleWebhookAsync(string json, string signature)
        {
            try
            {
                _logger.LogInformation("Processing Stripe webhook");

                var stripeEvent = EventUtility.ConstructEvent(json, signature, _configuration["Stripe:WebhookSecret"]);
                _logger.LogInformation("Received Stripe webhook: {EventType}", stripeEvent.Type);

                var result = await ProcessWebhookEventAsync(stripeEvent);

                if (!result.Success)
                {
                    _logger.LogWarning("Failed to process webhook event {EventType}: {Message}",
                        stripeEvent.Type, result.Message);
                }
                else
                {
                    _logger.LogInformation("Successfully processed webhook event {EventType}: {Message}",
                        stripeEvent.Type, result.Message);
                }

                return result;
            }
            catch (StripeException ex)
            {
                _logger.LogError(ex, "Stripe API error processing webhook");

                return new WebhookProcessResult
                {
                    Success = true,
                    Message = $"Webhook acknowledged with Stripe error: {ex.Message}",
                    EventType = "error"
                };
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database error processing webhook");

                return new WebhookProcessResult
                {
                    Success = false,
                    Message = "Database error - will retry",
                    EventType = "error"
                };
            }
            catch (TimeoutException ex)
            {
                _logger.LogError(ex, "Timeout processing webhook");

                return new WebhookProcessResult
                {
                    Success = false,
                    Message = "Timeout - will retry",
                    EventType = "error"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unknown error processing webhook");

                return new WebhookProcessResult
                {
                    Success = false,
                    Message = $"Unknown error - will retry: {ex.Message}",
                    EventType = "error"
                };
            }
        }

        public async Task<bool> ValidateWebhookSignatureAsync(string json, string signature)
        {
            try
            {
                var webhookSecret = _configuration["Stripe:WebhookSecret"];
                EventUtility.ConstructEvent(json, signature, webhookSecret);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Webhook signature validation failed");
                return false;
            }
        }

        private async Task<WebhookProcessResult> ProcessWebhookEventAsync(Stripe.Event stripeEvent)
        {
            try
            {
                var eventCategory = DetermineEventCategory(stripeEvent);

                switch (eventCategory)
                {
                    case "one-time":
                        return await HandleOneTimePaymentEvent(stripeEvent);

                    case "customer":
                        return await HandleCustomerEvent(stripeEvent);

                    default:
                        _logger.LogInformation("Unhandled webhook event type: {EventType}", stripeEvent.Type);
                        return new WebhookProcessResult
                        {
                            Success = true,
                            Message = "Event processed but not handled",
                            EventType = stripeEvent.Type
                        };
                }
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database error processing event {EventType}", stripeEvent.Type);
                return new WebhookProcessResult
                {
                    Success = false,
                    Message = "Database error",
                    EventType = stripeEvent.Type
                };
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Business logic error processing event {EventType}", stripeEvent.Type);
                return new WebhookProcessResult
                {
                    Success = true,
                    Message = ex.Message,
                    EventType = stripeEvent.Type
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing webhook event {EventType}", stripeEvent.Type);
                return new WebhookProcessResult
                {
                    Success = false,
                    Message = ex.Message,
                    EventType = stripeEvent.Type
                };
            }
        }

        private string DetermineEventCategory(Stripe.Event stripeEvent)
        {
            switch (stripeEvent.Type)
            {
                case "checkout.session.completed":
                    {
                        var session = stripeEvent.Data.Object as Stripe.Checkout.Session;
                        if (session?.Mode == "subscription" || !string.IsNullOrEmpty(session?.SubscriptionId))
                            return "subscription";
                        if (session?.Mode == "payment")
                            return "one-time";
                        if (session?.Mode == "setup")
                            return "setup";
                        return "unknown";
                    }

                case "payment_intent.succeeded":
                case "payment_intent.payment_failed":
                case "payment_intent.processing":
                case "payment_intent.canceled":
                    {
                        var pi = stripeEvent.Data.Object as Stripe.PaymentIntent;

                        if (!string.IsNullOrEmpty(pi?.Description) &&
                            pi.Description.Contains("Subscription", StringComparison.OrdinalIgnoreCase))
                        {
                            return "subscription";
                        }

                        if (pi?.SetupFutureUsage == "off_session")
                        {
                            return "subscription";
                        }

                        if (pi?.PaymentMethodOptions?.Card?.SetupFutureUsage == "off_session")
                        {
                            return "subscription";
                        }

                        return "one-time";
                    }

                // Subscription-specific events: chắc chắn là subscription
                case "customer.subscription.created":
                case "customer.subscription.updated":
                case "customer.subscription.deleted":
                case "invoice.payment_succeeded":
                case "invoice.payment_failed":
                case "invoice.created":
                case "invoice.updated":
                case "invoice.finalized":
                    return "subscription";

                // Customer lifecycle (không phải payment category)
                case "customer.created":
                case "customer.updated":
                case "customer.deleted":
                    return "customer";

                default:
                    return "unknown";
            }
        }

        private async Task<WebhookProcessResult> HandleOneTimePaymentEvent(Stripe.Event stripeEvent)
        {
            _logger.LogInformation("Handling one-time payment event: {EventType}", stripeEvent.Type);

            switch (stripeEvent.Type)
            {
                case "checkout.session.completed":
                    return await HandleOneTimeCheckoutSessionCompleted(stripeEvent);
                case "payment_intent.succeeded":
                    return await HandleOneTimePaymentIntentSucceeded(stripeEvent);
                case "payment_intent.payment_failed":
                    return await HandleOneTimePaymentIntentFailed(stripeEvent);

                case "payment_intent.requires_action":
                    return await HandleOneTimePaymentIntentRequiresAction(stripeEvent);

                case "payment_intent.canceled":
                    return await HandleOneTimePaymentIntentCanceled(stripeEvent);

                default:
                    return new WebhookProcessResult
                    {
                        Success = true,
                        Message = "One-time payment event processed",
                        EventType = stripeEvent.Type
                    };
            }
        }

        private async Task<WebhookProcessResult> HandleCustomerEvent(Stripe.Event stripeEvent)
        {
            _logger.LogInformation("Handling customer event: {EventType}", stripeEvent.Type);

            // Route to customer service
            return new WebhookProcessResult
            {
                Success = true,
                Message = "Customer event processed",
                EventType = stripeEvent.Type
            };
        }


        #region One-Time Payment Hanlders

        private async Task<WebhookProcessResult> HandleOneTimeCheckoutSessionCompleted(Stripe.Event stripeEvent)
        {
            var session = stripeEvent.Data.Object as Session;
            if (session == null)
            {
                _logger.LogWarning("Checkout session completed event received but no session found");
                return new WebhookProcessResult
                {
                    Success = true,
                    Message = "Webhook processed - no session data found",
                    EventType = "checkout.session.completed"
                };
            }

            _logger.LogInformation("Received checkout session completed webhook: {SessionId}", session.Id);

            try
            {
                if (string.IsNullOrEmpty(session.PaymentIntentId))
                {
                    _logger.LogWarning("Session {SessionId} missing PaymentIntentId", session.Id);
                }

                var completionRequest = new PaymentCompletionRequest
                {
                    SessionId = session.Id,
                    PaymentIntentId = session.PaymentIntentId,
                    OrderId = session.Metadata?.TryGetValue("OrderId", out var orderId) == true
                        ? int.Parse(orderId)
                        : null
                };

                var result = await ProcessPaymentCompletionAsync(completionRequest);

                if (result.Success)
                {
                    try
                    {
                        // Get payment details to populate the event
                        var spec = new PaymentBySessionIdSpecification(session.Id);
                        var payment = await _unitOfWork.Payments.FirstOrDefaultAsync(spec);

                        if (payment != null)
                        {
                            await _publishEndpoint.Publish(new PaymentCompletedEvent
                            {
                                PaymentId = payment.Id,
                                OrderId = payment.OrderId,
                                OrderNumber = payment.OrderNumber,
                                BuyerId = payment.BuyerId,
                                Amount = payment.Amount,
                                Currency = payment.Currency,
                                PaymentProvider = "Stripe",
                                ProviderTransactionId = session.PaymentIntentId ?? session.Id,
                                CompletedAt = DateTime.UtcNow
                            });

                            _logger.LogInformation(
                                "Published PaymentCompletedEvent for payment {PaymentId}, order {OrderId}",
                                payment.Id, payment.OrderId);
                        }
                    }
                    catch (Exception publishEx)
                    {
                        _logger.LogError(publishEx,
                            "Failed to publish PaymentCompletedEvent for session {SessionId}",
                            session.Id);
                    }
                    return new WebhookProcessResult
                    {
                        Success = true,
                        Message = "Payment and order processed successfully",
                        EventType = "checkout.session.completed",
                        Data = new Dictionary<string, object>
                        {
                            {"SessionId", session.Id},
                            {"OrderId", result.OrderId?.ToString() ?? ""},
                            {"Status", "Completed"}
                        }
                    };
                }
                else
                {
                    // Business logic failed but payment was received
                    _logger.LogWarning("Payment completed but order failed: {Message}", result.Message);

                    // Update payment status to reflect failure
                    try
                    {
                        var spec = new PaymentBySessionIdSpecification(session.Id);

                        var payment = await _unitOfWork.Payments.FirstOrDefaultAsync(spec);
                        if (payment != null && payment.Status != Domain.Enums.PaymentStatus.Completed)
                        {
                            payment.Status = Domain.Enums.PaymentStatus.Failed;
                            payment.ErrorMessage = $"Order failed: {result.Message}";
                            await _unitOfWork.Payments.UpdateAsync(payment);
                        }
                    }
                    catch (Exception updateEx)
                    {
                        _logger.LogError(updateEx, "Failed to update payment status for session {SessionId}", session.Id);
                    }

                    return new WebhookProcessResult
                    {
                        Success = true,
                        Message = $"Payment acknowledged but order failed: {result.Message}",
                        EventType = "checkout.session.completed",
                        Data = new Dictionary<string, object>
                        {
                            {"SessionId", session.Id},
                            {"ErrorCode", result.ErrorCode ?? "UNKNOWN"},
                            {"Status", "PaymentReceivedOrderFailed"}
                        }
                    };
                }
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Database error processing payment for session {SessionId}", session.Id);

                return new WebhookProcessResult
                {
                    Success = false,
                    Message = "Database error - will retry",
                    EventType = "checkout.session.completed",
                    Data = new Dictionary<string, object>
                    {
                        {"SessionId", session.Id},
                        {"Error", "DatabaseError"}
                    }
                };
            }
            catch (TimeoutException ex)
            {
                _logger.LogError(ex, "Timeout processing payment for session {SessionId}", session.Id);

                return new WebhookProcessResult
                {
                    Success = false,
                    Message = "Timeout - will retry",
                    EventType = "checkout.session.completed"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error processing payment for session {SessionId}", session.Id);

                return new WebhookProcessResult
                {
                    Success = false,
                    Message = $"Unexpected error - will retry: {ex.Message}",
                    EventType = "checkout.session.completed",
                    Data = new Dictionary<string, object>
                    {
                        {"SessionId", session.Id},
                        {"Error", ex.Message}
                    }
                };
            }
        }

        private async Task<WebhookProcessResult> HandleOneTimePaymentIntentSucceeded(Stripe.Event stripeEvent)
        {
            var paymentIntent = stripeEvent.Data.Object as PaymentIntent;
            if (paymentIntent == null)
            {
                return new WebhookProcessResult
                {
                    Success = false,
                    Message = "Payment intent not found",
                    EventType = "payment_intent.succeeded"
                };
            }

            return new WebhookProcessResult
            {
                Success = true,
                Message = "Payment intent succeeded processed",
                EventType = "payment_intent.succeeded",
                Data = new Dictionary<string, object>
                {
                    {"PaymentIntentId", paymentIntent.Id},
                    {"Amount", paymentIntent.Amount},
                    {"Currency", paymentIntent.Currency}
                }
            };
        }

        private async Task<WebhookProcessResult> HandleOneTimePaymentIntentFailed(Stripe.Event stripeEvent)
        {
            var paymentIntent = stripeEvent.Data.Object as PaymentIntent;
            if (paymentIntent == null)
            {
                return new WebhookProcessResult
                {
                    Success = false,
                    Message = "Payment intent not found",
                    EventType = "payment_intent.payment_failed"
                };
            }

            _logger.LogInformation("Processing payment intent failed: {PaymentIntentId}", paymentIntent.Id);

            var spec = new PaymentByPaymentIntentIdSpecification(paymentIntent.Id);
            var payment = await _unitOfWork.Payments.FirstOrDefaultAsync(spec);
            if (payment != null)
            {
                // Categorize the failure based on error code
                var errorInfo = CategorizePaymentFailure(paymentIntent);

                payment.Status = Domain.Enums.PaymentStatus.Failed;
                payment.ErrorMessage = errorInfo.UserFriendlyMessage;

                // Store detailed error information in CallbackData
                var errorDetails = new
                {
                    ErrorCode = errorInfo.ErrorCode,
                    TechnicalMessage = errorInfo.TechnicalMessage,
                    StripeErrorCode = paymentIntent.LastPaymentError?.Code,
                    StripeDeclineCode = paymentIntent.LastPaymentError?.DeclineCode,
                    StripeErrorMessage = paymentIntent.LastPaymentError?.Message,
                    PaymentMethodType = paymentIntent.PaymentMethod?.Type,
                    PaymentIntentId = paymentIntent.Id
                };
                payment.Metadata = System.Text.Json.JsonSerializer.Serialize(errorDetails);

                await _unitOfWork.Payments.UpdateAsync(payment);
                try
                {
                    await _publishEndpoint.Publish(new PaymentFailedEvent
                    {
                        PaymentId = payment.Id,
                        OrderId = payment.OrderId,
                        OrderNumber = payment.OrderNumber,
                        BuyerId = payment.BuyerId,
                        FailureReason = errorInfo.UserFriendlyMessage,
                        PaymentProvider = "Stripe",
                        FailedAt = DateTime.UtcNow
                    });

                    _logger.LogInformation(
                        "Published PaymentFailedEvent for payment {PaymentId}, order {OrderId}",
                        payment.Id, payment.OrderId);
                }
                catch (Exception publishEx)
                {
                    _logger.LogError(publishEx,
                        "Failed to publish PaymentFailedEvent for PaymentIntent {PaymentIntentId}",
                        paymentIntent.Id);
                }
                _logger.LogWarning("Payment failed for {PaymentIntentId}: {ErrorCode} - {ErrorMessage}",
                    paymentIntent.Id, errorInfo.ErrorCode, errorInfo.TechnicalMessage);
            }

            var response = new WebhookProcessResult
            {
                Success = true,
                Message = "Payment intent failed processed",
                EventType = "payment_intent.payment_failed",
                Data = new Dictionary<string, object>
                {
                    {"PaymentIntentId", paymentIntent.Id},
                    {"ErrorCode", paymentIntent.LastPaymentError?.Code ?? "unknown"},
                    {"ErrorMessage", paymentIntent.LastPaymentError?.Message ?? "Unknown error"},
                    {"DeclineCode", paymentIntent.LastPaymentError?.DeclineCode ?? ""},
                    {"PaymentMethod", paymentIntent.PaymentMethod?.Type ?? "unknown"}
                }
            };

            if (!response.Success)
            {
                _logger.LogWarning("Failed to process payment intent failed for {PaymentIntentId}", paymentIntent.Id);
            }

            return response;
        }

        private async Task<WebhookProcessResult> HandleOneTimePaymentIntentRequiresAction(Stripe.Event stripeEvent)
        {
            var paymentIntent = stripeEvent.Data.Object as PaymentIntent;
            if (paymentIntent == null)
            {
                return new WebhookProcessResult
                {
                    Success = false,
                    Message = "Payment intent not found",
                    EventType = "payment_intent.requires_action"
                };
            }

            _logger.LogInformation("Processing payment intent requires action: {PaymentIntentId}", paymentIntent.Id);

            var spec = new PaymentByPaymentIntentIdSpecification(paymentIntent.Id);
            var payment = await _unitOfWork.Payments.FirstOrDefaultAsync(spec);

            if (payment != null)
            {
                payment.Status = Domain.Enums.PaymentStatus.RequiresAction;
                payment.ErrorMessage = "Payment requires additional authentication (3D Secure)";

                // Store 3D Secure requirement details in CallbackData
                var authDetails = new
                {
                    ErrorCode = "AUTHENTICATION_REQUIRED",
                    TechnicalMessage = "Payment requires 3D Secure authentication",
                    StripeErrorCode = paymentIntent.LastPaymentError?.Code,
                    StripeErrorMessage = paymentIntent.LastPaymentError?.Message,
                    NextActionType = paymentIntent.NextAction?.Type,
                    ClientSecret = paymentIntent.ClientSecret,
                    PaymentMethodType = paymentIntent.PaymentMethod?.Type,
                    PaymentIntentId = paymentIntent.Id
                };
                payment.Metadata = System.Text.Json.JsonSerializer.Serialize(authDetails);

                await _unitOfWork.Payments.UpdateAsync(payment);

                _logger.LogInformation("Updated payment for payment intent {PaymentIntentId} to requires action for 3D Secure authentication",
                    paymentIntent.Id);
            }

            var response = new WebhookProcessResult
            {
                Success = true,
                Message = "Payment intent requires action processed",
                EventType = "payment_intent.requires_action",
                Data = new Dictionary<string, object>
                {
                    {"PaymentIntentId", paymentIntent.Id},
                    {"NextAction", paymentIntent.NextAction?.Type ?? "unknown"},
                    {"ClientSecret", paymentIntent.ClientSecret ?? ""},
                    {"RequiresAction", true},
                    {"AuthenticationType", "3D Secure 2FA"}
                }
            };
            if (!response.Success)
            {
                _logger.LogWarning("Failed to process payment intent requires action for {PaymentIntentId}", paymentIntent.Id);
            }
            return response;
        }

        private async Task<WebhookProcessResult> HandleOneTimePaymentIntentCanceled(Stripe.Event stripeEvent)
        {
            var paymentIntent = stripeEvent.Data.Object as PaymentIntent;
            if (paymentIntent == null)
            {
                _logger.LogWarning("Payment intent canceled event received but no payment intent found");
                return new WebhookProcessResult
                {
                    Success = false,
                    Message = "No payment intent found in canceled event",
                    EventType = "payment_intent.canceled"
                };
            }

            _logger.LogInformation("Processing payment intent canceled: {PaymentIntentId}", paymentIntent.Id);

            var spec = new PaymentByPaymentIntentIdSpecification(paymentIntent.Id);
            var payment = await _unitOfWork.Payments.FirstOrDefaultAsync(spec);

            if (payment != null)
            {
                payment.Status = Domain.Enums.PaymentStatus.Cancelled;
                payment.ErrorMessage = $"Payment was canceled. Reason: {paymentIntent.CancellationReason ?? "Unknown"}";

                // Store cancellation details in CallbackData
                var cancelDetails = new
                {
                    ErrorCode = "PAYMENT_CANCELED",
                    TechnicalMessage = $"Payment canceled with reason: {paymentIntent.CancellationReason ?? "Unknown"}",
                    CancellationReason = paymentIntent.CancellationReason,
                    PaymentMethodType = paymentIntent.PaymentMethod?.Type,
                    PaymentIntentId = paymentIntent.Id,
                    Status = paymentIntent.Status
                };
                payment.Metadata = System.Text.Json.JsonSerializer.Serialize(cancelDetails);

                await _unitOfWork.Payments.UpdateAsync(payment);
                try
                {
                    await _publishEndpoint.Publish(new PaymentFailedEvent
                    {
                        PaymentId = payment.Id,
                        OrderId = payment.OrderId,
                        OrderNumber = payment.OrderNumber,
                        BuyerId = payment.BuyerId,
                        FailureReason = $"Payment canceled: {paymentIntent.CancellationReason ?? "Unknown"}",
                        PaymentProvider = "Stripe",
                        FailedAt = DateTime.UtcNow
                    });

                    _logger.LogInformation(
                        "Published PaymentFailedEvent for canceled payment {PaymentId}",
                        payment.Id);
                }
                catch (Exception publishEx)
                {
                    _logger.LogError(publishEx,
                        "Failed to publish PaymentFailedEvent for canceled PaymentIntent {PaymentIntentId}",
                        paymentIntent.Id);
                }
                _logger.LogInformation("Updated payment for payment intent {PaymentIntentId} to cancelled with reason: {CancellationReason}",
                    paymentIntent.Id, paymentIntent.CancellationReason);
            }

            var response = new WebhookProcessResult
            {
                Success = true,
                Message = "Payment intent canceled processed",
                EventType = "payment_intent.canceled",
                Data = new Dictionary<string, object>
                {
                    {"PaymentIntentId", paymentIntent.Id},
                    {"Status", paymentIntent.Status},
                    {"CancellationReason", paymentIntent.CancellationReason ?? "unknown"}
                }
            };
            if (!response.Success)
            {
                _logger.LogWarning("Failed to process payment intent canceled for {PaymentIntentId}", paymentIntent.Id);
            }
            return response;
        }

        private async Task<StripePaymentProcessResult> ProcessPaymentCompletionAsync(PaymentCompletionRequest request)
        {
            try
            {
                _logger.LogInformation("Processing payment completion for request");

                // Validate request similar to PaymentsController.CompletePayment
                if (request == null)
                {
                    return new StripePaymentProcessResult
                    {
                        Success = false,
                        Message = "Payment completion request is required",
                        ErrorCode = "INVALID_REQUEST"
                    };
                }

                // Use SessionId if available, otherwise fall back to PaymentSessionId
                var sessionId = request.SessionId ?? request.PaymentSessionId;
                if (string.IsNullOrEmpty(sessionId))
                {
                    return new StripePaymentProcessResult
                    {
                        Success = false,
                        Message = "Payment session ID is required",
                        ErrorCode = "MISSING_SESSION_ID"
                    };
                }

                _logger.LogInformation("Processing payment completion for session {SessionId}", sessionId);

                var spec = new PaymentBySessionIdSpecification(sessionId);
                var payment = await _unitOfWork.Payments.FirstOrDefaultAsync(spec);
                if (payment?.Status == Domain.Enums.PaymentStatus.Completed)
                {
                    _logger.LogInformation(
                        "Payment for session {SessionId} already completed with booking {OrderId}, returning cached result",
                        sessionId, payment.OrderId);

                    return new StripePaymentProcessResult
                    {
                        Success = true,
                        Message = "Payment already processed",
                        PaymentMethod = "Stripe",
                        OrderId = payment.OrderId,
                        Metadata = new Dictionary<string, object>
                        {
                            {"SessionId", sessionId},
                            {"Status", "AlreadyCompleted"},
                            {"OrderId", payment.OrderId},
                            {"CompletedAt", payment.CreatedDate}
                        }
                    };
                }

                // Get session from Stripe
                var service = new SessionService();
                var session = await service.GetAsync(sessionId);

                // Check if session exists
                if (session == null)
                {
                    _logger.LogError("Stripe session {SessionId} not found", sessionId);
                    return new StripePaymentProcessResult
                    {
                        Success = false,
                        Message = "Payment session not found",
                        ErrorCode = "SESSION_NOT_FOUND"
                    };
                }

                // Check if session is expired
                if (session.ExpiresAt < DateTime.UtcNow)
                {
                    return new StripePaymentProcessResult
                    {
                        Success = false,
                        Message = "Payment session has expired",
                        ErrorCode = "SESSION_EXPIRED"
                    };
                }

                // Check payment status
                if (session.PaymentStatus != "paid")
                {
                    _logger.LogInformation("Payment for session {SessionId} already completed", sessionId);
                    return new StripePaymentProcessResult
                    {
                        Success = false,
                        Message = $"Payment not completed. Status: {session.PaymentStatus}",
                        ErrorCode = "PAYMENT_NOT_COMPLETED"
                    };
                }

                if (payment == null)
                {
                    return new StripePaymentProcessResult
                    {
                        Success = false,
                        Message = "Payment record not found",
                        ErrorCode = "PAYMENT_RECORD_NOT_FOUND"
                    };
                }

                // Check if payment is already completed
                if (payment.Status == Domain.Enums.PaymentStatus.Completed)
                {
                    return new StripePaymentProcessResult
                    {
                        Success = false,
                        Message = "Payment already completed",
                        PaymentMethod = "Stripe",
                        OrderId = payment.OrderId,
                        Metadata = new Dictionary<string, object>
                        {
                            {"SessionId", sessionId},
                            {"PaymentIntentId", session.PaymentIntentId ?? ""},
                            {"Amount", (decimal)(session.AmountTotal)},
                            {"Currency", session.Currency},
                            {"Status", "AlreadyCompleted"}
                        }
                    };
                }

                // Extract ReservationIds from session metadata (can be comma-separated)
                var reservationedIdStr = session.Metadata?.GetValueOrDefault("ReservationIds");
                if (string.IsNullOrEmpty(reservationedIdStr))
                {
                    return new StripePaymentProcessResult
                    {
                        Success = false,
                        Message = "ReservationIds not found in session metadata",
                        ErrorCode = "MISSING_LOCKED_IDS"
                    };
                }

                // Parse comma-separated reservation IDs
                var reservationIdStrings = reservationedIdStr.Split(',', StringSplitOptions.RemoveEmptyEntries);
                var validReservationIds = new List<string>();

                foreach (var reservationIdStr in reservationIdStrings)
                {
                    var trimmedId = reservationIdStr.Trim();
                    if (Guid.TryParse(trimmedId, out var reservationId))
                    {
                        validReservationIds.Add(reservationId.ToString());
                    }
                    else
                    {
                        _logger.LogWarning("Invalid reservation ID format: {ReservationId}", trimmedId);
                    }
                }

                if (!validReservationIds.Any())
                {
                    return new StripePaymentProcessResult
                    {
                        Success = false,
                        Message = "No valid reservation IDs found in session metadata",
                        ErrorCode = "INVALID_LOCK_IDS"
                    };
                }

                var paymentIntentService = new PaymentIntentService();
                var getOptions = new PaymentIntentGetOptions
                {
                    Expand = new List<string> { "payment_method", "latest_charge", "latest_charge.payment_method_details" }
                };
                var pi = await paymentIntentService.GetAsync(session.PaymentIntentId, getOptions);

                // Update payment record with booking ID and status
                var orderId = request.OrderId;
                payment.Status = Domain.Enums.PaymentStatus.Completed;
                payment.PaymentIntentId = session.PaymentIntentId;

                await _unitOfWork.Payments.UpdateAsync(payment);

                _logger.LogInformation("Successfully completed payment and created booking for session {SessionId}, booking {OrderId}",
                    sessionId, orderId);

                return new StripePaymentProcessResult
                {
                    Success = true,
                    Message = "Payment completed and booking created successfully",
                    PaymentMethod = "Stripe",
                    OrderId = orderId,
                    Metadata = new Dictionary<string, object>
                    {
                        {"SessionId", sessionId},
                        {"PaymentIntentId", session.PaymentIntentId ?? ""},
                        {"Amount", (decimal)(session.AmountTotal)},
                        {"Currency", session.Currency},
                        {"CompletedAt", DateTime.UtcNow},
                        {"ReservationIds", string.Join(",", validReservationIds)},
                        {"TotalPrice", payment.Amount},
                    }
                };
            }
            catch (StripeException ex)
            {
                _logger.LogError(ex, "Stripe error processing payment completion: {StripeError}", ex.Message);
                return new StripePaymentProcessResult
                {
                    Success = false,
                    Message = $"Stripe error: {ex.Message}",
                    ErrorCode = "STRIPE_ERROR",
                    PaymentMethod = "Stripe"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing payment completion");
                return new StripePaymentProcessResult
                {
                    Success = false,
                    Message = "An unexpected error occurred during payment completion",
                    ErrorCode = "INTERNAL_ERROR",
                    PaymentMethod = "Stripe"
                };
            }
        }

        /// <summary>
        /// Categorizes payment failure based on Stripe error codes
        /// </summary>
        private PaymentFailureInfo CategorizePaymentFailure(Stripe.PaymentIntent paymentIntent)
        {
            var lastError = paymentIntent.LastPaymentError;
            if (lastError == null)
            {
                return new PaymentFailureInfo
                {
                    ErrorCode = "UNKNOWN_ERROR",
                    UserFriendlyMessage = "Payment failed for unknown reason",
                    TechnicalMessage = "No error details available"
                };
            }

            var errorCode = lastError.Code?.ToUpperInvariant() ?? "";
            var declineCode = lastError.DeclineCode?.ToUpperInvariant() ?? "";
            var errorMessage = lastError.Message ?? "";

            return errorCode switch
            {
                "CARD_DECLINED" => new PaymentFailureInfo
                {
                    ErrorCode = "CARD_DECLINED",
                    UserFriendlyMessage = GetCardDeclineMessage(declineCode),
                    TechnicalMessage = $"Card declined: {errorMessage}"
                },

                "EXPIRED_CARD" => new PaymentFailureInfo
                {
                    ErrorCode = "EXPIRED_CARD",
                    UserFriendlyMessage = "Your card has expired. Please use a different card.",
                    TechnicalMessage = $"Expired card: {errorMessage}"
                },

                "INCORRECT_CVC" => new PaymentFailureInfo
                {
                    ErrorCode = "INCORRECT_CVC",
                    UserFriendlyMessage = "The CVC code you entered is incorrect. Please check and try again.",
                    TechnicalMessage = $"Incorrect CVC: {errorMessage}"
                },

                "INSUFFICIENT_FUNDS" => new PaymentFailureInfo
                {
                    ErrorCode = "INSUFFICIENT_FUNDS",
                    UserFriendlyMessage = "Your card has insufficient funds. Please use a different card or add funds.",
                    TechnicalMessage = $"Insufficient funds: {errorMessage}"
                },

                "INVALID_CVC" => new PaymentFailureInfo
                {
                    ErrorCode = "INVALID_CVC",
                    UserFriendlyMessage = "The CVC code you entered is invalid. Please check and try again.",
                    TechnicalMessage = $"Invalid CVC: {errorMessage}"
                },

                "PROCESSING_ERROR" => new PaymentFailureInfo
                {
                    ErrorCode = "PROCESSING_ERROR",
                    UserFriendlyMessage = "There was an error processing your payment. Please try again.",
                    TechnicalMessage = $"Processing error: {errorMessage}"
                },

                "AUTHENTICATION_REQUIRED" => new PaymentFailureInfo
                {
                    ErrorCode = "AUTHENTICATION_REQUIRED",
                    UserFriendlyMessage = "Your payment requires additional authentication. Please complete the verification.",
                    TechnicalMessage = $"Authentication required: {errorMessage}"
                },

                _ => new PaymentFailureInfo
                {
                    ErrorCode = errorCode,
                    UserFriendlyMessage = "Payment failed. Please try again or use a different payment method.",
                    TechnicalMessage = $"Unknown error ({errorCode}): {errorMessage}"
                }
            };
        }

        #endregion

        /// <summary>
        /// Gets user-friendly message for card decline codes
        /// </summary>
        private string GetCardDeclineMessage(string declineCode)
        {
            return declineCode switch
            {
                "GENERIC_DECLINE" => "Your card was declined. Please contact your bank or use a different card.",
                "LOST_CARD" => "Your card was declined. Please contact your bank immediately.",
                "STOLEN_CARD" => "Your card was declined. Please contact your bank immediately.",
                "INSUFFICIENT_FUNDS" => "Your card has insufficient funds. Please use a different card or add funds.",
                "EXPIRED_CARD" => "Your card has expired. Please use a different card.",
                "INVALID_CVC" => "The CVC code you entered is invalid. Please check and try again.",
                "INVALID_NUMBER" => "The card number you entered is invalid. Please check and try again.",
                "PROCESSING_ERROR" => "There was an error processing your payment. Please try again.",
                _ => "Your card was declined. Please contact your bank or use a different card."
            };
        }

        /// <summary>
        /// Information about payment failure
        /// </summary>
        private class PaymentFailureInfo
        {
            public string ErrorCode { get; set; } = string.Empty;
            public string UserFriendlyMessage { get; set; } = string.Empty;
            public string TechnicalMessage { get; set; } = string.Empty;
        }
    }
}
