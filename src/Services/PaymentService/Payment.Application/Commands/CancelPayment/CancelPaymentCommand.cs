using MediatR;

namespace Payment.Application.Commands.CancelPayment
{
    public record CancelPaymentCommand : IRequest
    {
        public int PaymentId { get; init; }
    }
}
