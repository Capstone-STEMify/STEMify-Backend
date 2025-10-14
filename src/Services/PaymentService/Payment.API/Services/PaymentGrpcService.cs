using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using MediatR;
using Payment.Application.Commands.CancelPayment;
using Payment.Application.Commands.CreatePayment;
using Payment.Domain.Enums;
using Shared.Protos.Payment;

namespace Payment.API.Services
{
    public class PaymentGrpcService : PaymentService.PaymentServiceBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<PaymentGrpcService> _logger;

        public PaymentGrpcService(
            IMediator mediator,
            ILogger<PaymentGrpcService> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        public override async Task<CreatePaymentResponse> CreatePayment(
            Shared.Protos.Payment.CreatePaymentRequest request,
            ServerCallContext context)
        {
            _logger.LogInformation("Creating payment for OrderId: {OrderId}", request.OrderId);

            var command = new CreatePaymentCommand
            {
                OrderId = request.OrderId,
                OrderNumber = request.OrderNumber,
                Amount = (decimal)request.Amount,
                Currency = request.Currency,
                // Provider and Method mapping may need adjustment based on your enums
                Provider = System.Enum.TryParse<PaymentProvider>(request.Provider, out var provider) ? provider : PaymentProvider.Stripe,
                Method = System.Enum.TryParse<PaymentMethod>(request.Method, out var method) ? method : PaymentMethod.EWallet,
                ReturnUrl = request.ReturnUrl,
                CancelUrl = request.CancelUrl,
                BuyerId = Guid.Parse(request.UserId),
                Metadata = request.Metadata.ToDictionary(kv => kv.Key, kv => kv.Value)
            };

            var result = await _mediator.Send(command, context.CancellationToken);

            return new CreatePaymentResponse
            {
                PaymentId = result.PaymentId,
                PaymentUrl = result.PaymentUrl ?? string.Empty
            };
        }

        public override async Task<Empty> CancelPayment(CancelPaymentRequest request, ServerCallContext context)
        {
            var command = new CancelPaymentCommand
            {
                PaymentId = request.PaymentId,
            };
            await _mediator.Send(command, context.CancellationToken);
            return new Empty();
        }
    }
}