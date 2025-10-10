using MediatR;
using Order.Application.Commands.CreateOrder;

namespace Order.Application.Commands.CreateFromQuote
{
    public class CreateFromQuoteCommand : IRequest<CreateOrderResponse>
    {
        public int QuoteId { get; set; }
        public int CartId { get; set; }
        public string UserId { get; set; }
    }
}
