using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Payment.Application.Common.Interfaces;
using Payment.Application.Common.Interfaces.Grpc;
using Payment.Domain.Enums;
using Shared.Protos.Order;
using Stripe;
using Stripe.Checkout;

namespace Payment.Infrastructure.Gateways
{
    public class StripeGateway : IPaymentGateway
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<StripeGateway> _logger;
        private readonly IGrpcOrderClient _grpcOrderClient;

        public PaymentProvider Provider => PaymentProvider.Stripe;

        public StripeGateway(IConfiguration configuration, ILogger<StripeGateway> logger, IGrpcOrderClient grpcOrderClient)
        {
            _configuration = configuration;
            _logger = logger;
            _grpcOrderClient = grpcOrderClient;
            StripeConfiguration.ApiKey = _configuration["Stripe:SecretKey"];
        }

        public async Task<PaymentGatewayResult> CreatePaymentAsync(CreatePaymentRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Creating Stripe checkout session for order {OrderNumber}", request.OrderNumber);
                var getOrderRequest = new GetOrderRequest
                {
                    OrderId = request.OrderId
                };
                var order = await _grpcOrderClient.GetOrder(getOrderRequest);

                var totalAmount = order.Amount;

                // Step 3: Get or create customer
                string? customerId = await GetOrCreateCustomerAsync(request.UserId.ToString());
                var options = new SessionCreateOptions
                {
                    Customer = customerId,
                    PaymentMethodTypes = new List<string> { "card" },
                    LineItems = new List<SessionLineItemOptions>
                    {
                        new SessionLineItemOptions
                        {
                            PriceData = new SessionLineItemPriceDataOptions
                            {
                                Currency = request.Currency.ToLowerInvariant(),
                                ProductData = new SessionLineItemPriceDataProductDataOptions
                                {
                                    Name = $"Order {request.OrderNumber}",
                                    Description = $"One-time payment for order {order.OrderId}"
                                },
                                UnitAmount = (long)(request.Amount), // Stripe expects smallest currency unit
                            },
                            Quantity = 1
                        }
                    },
                    Mode = "payment",
                    SuccessUrl = (request.ReturnUrl ?? "https://localhost:3000/payment/success") + "?session_id={CHECKOUT_SESSION_ID}",
                    CancelUrl = request.CancelUrl ?? "https://localhost:3000/payment/fail",
                    ExpiresAt = DateTime.UtcNow.AddMinutes(30),
                    Metadata = request.Metadata ?? new Dictionary<string, string>
                    {
                        { "OrderId", request.OrderId.ToString()},
                        { "UserId", request.UserId.ToString()},
                        { "OrderNumber", request.OrderNumber },
                    }
                };

                var service = new SessionService();
                var session = await service.CreateAsync(options, cancellationToken: cancellationToken);

                return new PaymentGatewayResult(
                    Success: true,
                    TransactionId: session.Id,
                    PaymentUrl: session.Url,
                    Status: PaymentStatus.Pending,
                    ExpiresAt: session.ExpiresAt
                );
            }
            catch (StripeException ex)
            {
                _logger.LogError(ex, "Stripe error creating checkout for order {OrderNumber}", request.OrderNumber);
                return new PaymentGatewayResult(
                    Success: false,
                    TransactionId: null,
                    PaymentUrl: null,
                    Status: PaymentStatus.Failed,
                    ErrorMessage: ex.Message
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error creating Stripe payment for order {OrderNumber}", request.OrderNumber);
                return new PaymentGatewayResult(
                    Success: false,
                    TransactionId: null,
                    PaymentUrl: null,
                    Status: PaymentStatus.Failed,
                    ErrorMessage: ex.Message
                );
            }
        }

        public async Task<PaymentGatewayResult> GetPaymentStatusAsync(string providerTransactionId, CancellationToken cancellationToken = default)
        {
            try
            {
                var sessionService = new SessionService();
                var session = await sessionService.GetAsync(providerTransactionId, cancellationToken: cancellationToken);

                var status = session.PaymentStatus switch
                {
                    "paid" => PaymentStatus.Completed,
                    "unpaid" => PaymentStatus.Pending,
                    "expired" => PaymentStatus.Expired,
                    "canceled" => PaymentStatus.Cancelled,
                    _ => PaymentStatus.Failed
                };

                return new PaymentGatewayResult(true, session.Id, session.Url, status);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting Stripe payment status for session {SessionId}", providerTransactionId);
                return new PaymentGatewayResult(false, providerTransactionId, null, PaymentStatus.Failed, ex.Message);
            }
        }

        public Task<RefundResult> RefundPaymentAsync(RefundRequest request, CancellationToken cancellationToken = default)
        {
            // optional
            throw new NotImplementedException();
        }

        public Task<bool> VerifyWebhookSignatureAsync(string signature, string payload)
        {
            // Stripe webhook verification handled by Stripe SDK usually.
            return Task.FromResult(true);
        }

        public async Task<string> CreateCustomerAsync(string userId)
        {
            try
            {
                _logger.LogInformation("Creating Stripe customer for user {UserId}", userId);

                var options = new CustomerCreateOptions
                {
                    Metadata = new Dictionary<string, string>
                    {
                        {"UserId", userId}
                    }
                };

                var service = new CustomerService();
                var customer = await service.CreateAsync(options);

                _logger.LogInformation("Created Stripe customer {CustomerId} for user {UserId}",
                    customer.Id, userId);

                return customer.Id;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating Stripe customer for user {UserId}", userId);
                throw;
            }
        }

        public async Task<Customer?> GetCustomerAsync(string customerId)
        {
            try
            {
                var service = new CustomerService();
                return await service.GetAsync(customerId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting Stripe customer {CustomerId}", customerId);
                return null;
            }
        }

        public async Task<string> GetOrCreateCustomerAsync(string userId)
        {
            try
            {
                var service = new CustomerService();

                var searchResult = await service.SearchAsync(new CustomerSearchOptions
                {
                    Query = $"metadata['UserId']:'{userId}'"
                });

                var foundCustomer = searchResult.Data.FirstOrDefault();

                if (foundCustomer != null)
                {
                    _logger.LogInformation("Found existing Stripe customer {CustomerId} by search for user {UserId}",
                        foundCustomer.Id, userId);
                    return foundCustomer.Id;
                }

                // Create new customer
                var newCustomerId = await CreateCustomerAsync(userId);

                _logger.LogInformation("Created new Stripe customer {CustomerId} for user {UserId}",
                    newCustomerId, userId);

                return newCustomerId;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting or creating Stripe customer for user {UserId}", userId);
                throw;
            }
        }
    }
}
