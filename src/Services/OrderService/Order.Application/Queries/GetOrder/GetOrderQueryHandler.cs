using MediatR;
using Order.Application.Common.Interfaces;
using Order.Application.Specifications;
using Shared.Protos.Order;

namespace Order.Application.Queries.GetOrder
{
    public class GetOrderQueryHandler :
     IRequestHandler<GetOrderQuery, OrderResponse>
    {
        private readonly IOrderUnitOfWork _unitOfWork;

        public GetOrderQueryHandler(IOrderUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OrderResponse> Handle(
            GetOrderQuery request,
            CancellationToken cancellationToken
        )
        {
            var spec = new OrderByIdSpecification(request.OrderId);

            var order = await _unitOfWork.Orders.FirstOrDefaultAsync(spec, cancellationToken);
            if (order == null)
            {
                return null;
            }

            var response = new OrderResponse
            {
                OrderId = order.Id,
                UserId = order.BuyerId.ToString(),
                Amount = (double)order.Amount,
                Status = order.Status.ToString(),
                OrderNumber = order.OrderNumber,
            };

            // Add order details
            if (order.OrderItems != null)
            {
                response.OrderDetails.AddRange(
                    order.OrderItems.Select(item => new OrderDetail
                    {
                        OrderId = order.Id,
                        ProductId = item.ProductId
                    })
                );
            }

            return response;
        }
    }
}