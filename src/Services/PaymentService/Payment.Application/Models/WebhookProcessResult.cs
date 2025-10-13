using System.ComponentModel.DataAnnotations;

namespace Payment.Application.Models
{
    public class StripePaymentIntentResponse
    {
        public string PaymentIntentId { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string ClientSecret { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Currency { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    /// <summary>
    /// Result of Stripe payment processing
    /// </summary>
    public class StripePaymentProcessResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? ErrorCode { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public int? OrderId { get; set; }
        public bool RedirectToPayment { get; set; }
        public string PaymentUrl { get; set; } = string.Empty;
        public Dictionary<string, object> Metadata { get; set; } = new();

        // Additional properties for enhanced payment validation
        public bool RequiresAction { get; set; }
        public string? ClientSecret { get; set; }
        public bool IsPending { get; set; }
        public string? FailureReason { get; set; }
    }
    public class OneTimePaymentRequest
    {
        public int OrderId { get; set; }
        
        public string SessionId { get; set; } = string.Empty;

        public string ReturnUrl { get; set; } = string.Empty;

        public string CancelUrl { get; set; } = string.Empty;
    }

    /// <summary>
    /// Response model for one-time payment checkout session
    /// </summary>
    public class OneTimePaymentResponse
    {
        /// <summary>
        /// Stripe checkout session ID
        /// </summary>
        public string SessionId { get; set; } = string.Empty;

        /// <summary>
        /// URL to redirect user to complete payment
        /// </summary>
        public string CheckoutUrl { get; set; } = string.Empty;

        /// <summary>
        /// Stripe publishable key for frontend
        /// </summary>
        public string PublishableKey { get; set; } = string.Empty;

        /// <summary>
        /// Type of payment (always "OneTime")
        /// </summary>
        public string PaymentType { get; set; } = "OneTime";

        /// <summary>
        /// When the checkout session expires
        /// </summary>
        public DateTime? ExpiresAt { get; set; }

        /// <summary>
        /// Payment amount (resolved from lock)
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// Payment currency (resolved from lock)
        /// </summary>
        public string Currency { get; set; } = string.Empty;

        /// <summary>
        /// Product name (resolved from lock)
        /// </summary>
        public string ProductName { get; set; } = string.Empty;

        /// <summary>
        /// Product description (resolved from lock)
        /// </summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Booking identifier if already created; null at checkout creation time
        /// </summary>
        public int? PaymentId { get; set; }
    }

    /// <summary>
    /// Request model for payment intent creation
    /// </summary>
    public class PaymentIntentRequest
    {
        /// <summary>
        /// User identifier who is making the payment
        /// </summary>
        [Required]
        public string UserId { get; set; } = string.Empty;

        /// <summary>
        /// Reservation ID for the facility booking (server will resolve facility details)
        /// </summary>
        [Required]
        public int ReservationId { get; set; }

        /// <summary>
        /// Payment method ID from Stripe
        /// </summary>
        [Required]
        public string PaymentMethodId { get; set; } = string.Empty;
    }

    public class WebhookProcessResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string EventType { get; set; } = string.Empty;
        public Dictionary<string, object> Data { get; set; } = new();
    }
    public class PaymentCompletionRequest
    {
        /// <summary>
        /// Payment session identifier (for checkout sessions)
        /// </summary>
        public string? SessionId { get; set; }

        /// <summary>
        /// Payment session identifier (legacy field for backward compatibility)
        /// </summary>
        public string? PaymentSessionId { get; set; }

        /// <summary>
        /// Payment intent identifier (for payment intents)
        /// </summary>
        public string? PaymentIntentId { get; set; }

        /// <summary>
        /// Payment gateway name that processed the payment
        /// </summary>
        public string GatewayName { get; set; } = string.Empty;

        /// <summary>
        /// Payment callback data from the gateway
        /// </summary>
        public string? CallbackData { get; set; }

        /// <summary>
        /// User identifier who made the payment
        /// </summary>
        [Required]
        public string UserId { get; set; } = string.Empty;

        /// <summary>
        /// Order identifier associated with the payment
        /// </summary>
        public int? OrderId { get; set; }

        /// <summary>
        /// When the payment processing started
        /// </summary>
        public DateTime PaymentStartTime { get; set; } = DateTime.UtcNow;
    }
}
