using MediatR;

namespace Order.Application.Commands.CancelOrder
{
    public class CancelOrderCommand : IRequest
    {
        public int OrderId { get; set; }
        public string reason { get; set; }
    }
}
