using MediatR;

namespace Order.Application.Commands.MarkOrderFailed
{
    public class MarkOrderFailedCommand : IRequest
    {
        public int OrderId { get; set; }
        public string reason { get; set; }
    }
}
