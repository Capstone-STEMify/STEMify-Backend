using MediatR;

namespace Order.Application.Commands.MarkPaidOrder
{
    public class MarkPaidOrderCommand : IRequest
    {
        public int OrderId { get; set; }
        public int PaymentId { get; set; }
    }
}
