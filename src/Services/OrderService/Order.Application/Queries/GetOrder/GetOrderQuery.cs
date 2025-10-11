using MediatR;
using Shared.Protos.Order;

namespace Order.Application.Queries.GetOrder
{
    public class GetOrderQuery : IRequest<OrderResponse>
    {
        public int OrderId { get; set; }
    }
}
