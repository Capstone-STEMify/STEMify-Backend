using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Payment.Application.Common.Interfaces;
using Payment.Application.Common.Interfaces.Grpc;
using Payment.Application.Common.Interfaces.Stripe;
using Payment.Application.Models;
using Payment.Application.Specifications;
using Payment.Domain.Enums;
using Shared.Protos.Order;
using Stripe;
using Stripe.Checkout;
using System.Globalization;

namespace Payment.Infrastructure.Services.StripeGateway
{
    /// <summary>
    /// Stripe implementation for one-time payment operations
    /// </summary>
    public class StripeOneTimePaymentService : IOneTimePaymentService
    {
        private readonly IConfiguration _configuration;
        private readonly IPaymentUnitOfWork _unitOfWork;
        private readonly IGrpcOrderClient _grpcOrderClient;
        private readonly ICustomerService _customerService;

        private readonly ILogger<StripeOneTimePaymentService> _logger;

        public StripeOneTimePaymentService(
            IConfiguration configuration,
            IPaymentUnitOfWork unitOfWork,
            IGrpcOrderClient grpcOrderClient,
            ICustomerService customerService,

            ILogger<StripeOneTimePaymentService> logger)
        {
            _configuration = configuration;
            _grpcOrderClient = grpcOrderClient;
            _unitOfWork = unitOfWork;
            _logger = logger;
            _customerService = customerService;

            StripeConfiguration.ApiKey = _configuration["Stripe:SecretKey"];
        }

        public async Task<OneTimePaymentResponse> CreateCheckoutSessionAsync(OneTimePaymentRequest request, string userId)
        {
            try
            {
                var getOrderRequest = new GetOrderRequest
                {
                    OrderId = request.OrderId
                };
                var order = await _grpcOrderClient.GetOrder(getOrderRequest);

                var totalAmount = order.Amount;

                // Step 3: Get or create customer
                string? customerId = await _customerService.GetOrCreateCustomerAsync(userId);

                // Step 4: Create checkout session
                var options = new SessionCreateOptions
                {
                    Customer = customerId,
                    PaymentMethodTypes = GetSupportedPaymentMethods(),
                    PaymentMethodOptions = new SessionPaymentMethodOptionsOptions
                    {
                        Card = new SessionPaymentMethodOptionsCardOptions
                        {
                            RequestThreeDSecure = "automatic"
                        },
                    },
                    LineItems = new List<SessionLineItemOptions>
                    {
                        new SessionLineItemOptions
                        {
                            PriceData = new SessionLineItemPriceDataOptions
                            {
                                Currency = "VND",
                                ProductData = new SessionLineItemPriceDataProductDataOptions
                                {
                                    Name =  $"Court Booking - Order {order.OrderId}",
                                    Description = $"One-time payment for order {order.OrderId}"
                                },
                                UnitAmount = (long)totalAmount,
                            },
                            Quantity = 1,
                        },
                    },
                    Mode = "payment",
                    SuccessUrl = (request.ReturnUrl ?? "https://localhost:3000/payment/success") + "?session_id={CHECKOUT_SESSION_ID}",
                    CancelUrl = request.CancelUrl ?? "https://localhost:3000/payment/fail",
                    ExpiresAt = DateTime.UtcNow.AddMinutes(32),
                    Metadata = new Dictionary<string, string>
                    {
                        {"OrderId", request.OrderId.ToString()},
                        {"UserId", userId},
                    }
                };

                var service = new SessionService();
                var session = await service.CreateAsync(options);

                // Create payment record for tracking
                var payment = new Domain.Entities.Payment
                {
                    OrderId = order.OrderId,
                    BuyerId = Guid.Parse(userId),
                    OrderNumber = order.OrderNumber,
                    Amount = (decimal)totalAmount,
                    Currency = "VND",
                    Status = PaymentStatus.Pending,
                    Provider = PaymentProvider.Stripe,
                    Method = Domain.Enums.PaymentMethod.CreditCard,
                    SessionId = session.Id,
                    PaymentUrl = session.Url,
                    ReturnUrl = request.ReturnUrl,
                    CancelUrl = request.CancelUrl,
                    ExpiresAt = session.ExpiresAt
                };


                await _unitOfWork.Payments.AddAsync(payment);

                _logger.LogInformation("Created one-time payment checkout session {SessionId} for user {UserId}",
                    session.Id, userId);

                return new OneTimePaymentResponse
                {
                    SessionId = session.Id,
                    CheckoutUrl = session.Url,
                    PublishableKey = _configuration["Stripe:PublishableKey"],
                    PaymentType = "OneTime",
                    ExpiresAt = session.ExpiresAt,
                    Amount = (decimal)totalAmount,
                    Currency = "SGD",
                    ProductName = $"Court Booking - Order {order.OrderId}",
                    Description = $"One-time payment for order {order.OrderId}"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating one-time payment checkout session for user {UserId} with locks",
                    userId);
                throw;
            }
        }

        public async Task<StripePaymentProcessResult> ProcessPaymentCompletionAsync(PaymentCompletionRequest request)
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

        private List<string> GetSupportedPaymentMethods()
        {
            return new List<string>
            {
                "card",        // Credit card, debit card
            };
        }

        /// <summary>
        /// Validates card payment and handles 3D Secure 2FA
        /// </summary>
        private async Task<StripePaymentProcessResult> ValidateCardPaymentAsync(PaymentIntent paymentIntent)
        {
            try
            {
                _logger.LogInformation("Validating card payment for payment intent {PaymentIntentId}", paymentIntent.Id);

                // Check payment intent status
                switch (paymentIntent.Status.ToUpperInvariant())
                {
                    case "SUCCEEDED":
                        _logger.LogInformation("Card payment succeeded for payment intent {PaymentIntentId}", paymentIntent.Id);
                        return new StripePaymentProcessResult
                        {
                            Success = true,
                            Message = "Card payment validated successfully",
                            PaymentMethod = "card"
                        };

                    case "REQUIRES_ACTION":
                        _logger.LogInformation("Card payment requires 3D Secure authentication for payment intent {PaymentIntentId}", paymentIntent.Id);
                        return new StripePaymentProcessResult
                        {
                            Success = false,
                            Message = "Card payment requires 3D Secure authentication",
                            ErrorCode = "REQUIRES_3DS_AUTH",
                            PaymentMethod = "card",
                            RequiresAction = true,
                            ClientSecret = paymentIntent.ClientSecret
                        };

                    case "REQUIRES_PAYMENT_METHOD":
                        _logger.LogWarning("Card payment failed - requires new payment method for payment intent {PaymentIntentId}", paymentIntent.Id);
                        return await HandleCardPaymentError(paymentIntent, "Payment method declined or invalid");

                    case "REQUIRES_CONFIRMATION":
                        _logger.LogInformation("Card payment requires confirmation for payment intent {PaymentIntentId}", paymentIntent.Id);
                        return new StripePaymentProcessResult
                        {
                            Success = false,
                            Message = "Payment requires confirmation",
                            ErrorCode = "REQUIRES_CONFIRMATION",
                            PaymentMethod = "card"
                        };

                    case "PROCESSING":
                        _logger.LogInformation("Card payment is processing for payment intent {PaymentIntentId}", paymentIntent.Id);
                        return new StripePaymentProcessResult
                        {
                            Success = false,
                            Message = "Payment is being processed",
                            ErrorCode = "PAYMENT_PROCESSING",
                            PaymentMethod = "card",
                            IsPending = true
                        };

                    case "CANCELED":
                        _logger.LogWarning("Card payment was canceled for payment intent {PaymentIntentId}", paymentIntent.Id);
                        return await HandleCardPaymentError(paymentIntent, "Payment was canceled");

                    default:
                        _logger.LogError("Unknown payment intent status {Status} for payment intent {PaymentIntentId}",
                            paymentIntent.Status, paymentIntent.Id);
                        return await HandleCardPaymentError(paymentIntent, $"Unknown payment status: {paymentIntent.Status}");
                }
            }
            catch (StripeException ex)
            {
                _logger.LogError(ex, "Stripe error validating card payment for payment intent {PaymentIntentId}", paymentIntent.Id);
                return await HandleCardPaymentError(paymentIntent, $"Stripe error: {ex.Message}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating card payment for payment intent {PaymentIntentId}", paymentIntent.Id);
                return await HandleCardPaymentError(paymentIntent, "Internal error during payment validation");
            }
        }

        /// <summary>
        /// Handles card payment errors with specific error categorization
        /// </summary>
        private async Task<StripePaymentProcessResult> HandleCardPaymentError(PaymentIntent paymentIntent, string errorMessage)
        {
            try
            {
                _logger.LogWarning("Handling card payment error for payment intent {PaymentIntentId}: {ErrorMessage}",
                    paymentIntent.Id, errorMessage);

                // Get the last payment attempt to extract specific error details
                // Note: PaymentIntent.Charges might not be available in all Stripe API versions
                // We'll use the payment intent's last payment error instead
                if (paymentIntent.LastPaymentError != null)
                {
                    var failureCode = paymentIntent.LastPaymentError.Code;
                    var failureMessage = paymentIntent.LastPaymentError.Message ?? errorMessage;

                    switch (failureCode)
                    {
                        case "card_declined":
                            return new StripePaymentProcessResult
                            {
                                Success = false,
                                Message = "Card was declined",
                                ErrorCode = "CARD_DECLINED",
                                PaymentMethod = "card",
                                FailureReason = failureMessage
                            };

                        case "expired_card":
                            return new StripePaymentProcessResult
                            {
                                Success = false,
                                Message = "Card has expired",
                                ErrorCode = "EXPIRED_CARD",
                                PaymentMethod = "card",
                                FailureReason = failureMessage
                            };

                        case "incorrect_cvc":
                            return new StripePaymentProcessResult
                            {
                                Success = false,
                                Message = "Incorrect CVC code",
                                ErrorCode = "INCORRECT_CVC",
                                PaymentMethod = "card",
                                FailureReason = failureMessage
                            };

                        case "insufficient_funds":
                            return new StripePaymentProcessResult
                            {
                                Success = false,
                                Message = "Insufficient funds",
                                ErrorCode = "INSUFFICIENT_FUNDS",
                                PaymentMethod = "card",
                                FailureReason = failureMessage
                            };

                        case "generic_decline":
                            return new StripePaymentProcessResult
                            {
                                Success = false,
                                Message = "Card declined for unknown reason",
                                ErrorCode = "GENERIC_DECLINE",
                                PaymentMethod = "card",
                                FailureReason = failureMessage
                            };

                        case "lost_card":
                            return new StripePaymentProcessResult
                            {
                                Success = false,
                                Message = "Card reported as lost",
                                ErrorCode = "LOST_CARD",
                                PaymentMethod = "card",
                                FailureReason = failureMessage
                            };

                        case "stolen_card":
                            return new StripePaymentProcessResult
                            {
                                Success = false,
                                Message = "Card reported as stolen",
                                ErrorCode = "STOLEN_CARD",
                                PaymentMethod = "card",
                                FailureReason = failureMessage
                            };

                        default:
                            return new StripePaymentProcessResult
                            {
                                Success = false,
                                Message = $"Card payment failed: {failureMessage}",
                                ErrorCode = "CARD_PAYMENT_FAILED",
                                PaymentMethod = "card",
                                FailureReason = failureMessage
                            };
                    }
                }

                // If no specific payment error details, return generic error
                return new StripePaymentProcessResult
                {
                    Success = false,
                    Message = errorMessage,
                    ErrorCode = "PAYMENT_FAILED",
                    PaymentMethod = "card"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error handling card payment error for payment intent {PaymentIntentId}", paymentIntent.Id);
                return new StripePaymentProcessResult
                {
                    Success = false,
                    Message = "Error processing payment failure",
                    ErrorCode = "ERROR_HANDLING_FAILURE",
                    PaymentMethod = "card"
                };
            }
        }
    }
}
