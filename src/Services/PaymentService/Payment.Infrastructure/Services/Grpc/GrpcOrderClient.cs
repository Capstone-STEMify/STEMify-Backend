using Microsoft.Extensions.Logging;
using Payment.Application.Common.Interfaces.Grpc;
using Shared.Exceptions;
using Shared.Protos.Order;

namespace Payment.Infrastructure.Services.Grpc
{
    public class GrpcOrderClient : IGrpcOrderClient
    {
        private readonly ILogger<GrpcOrderClient> _logger;
        private readonly OrderService.OrderServiceClient _client;

        public GrpcOrderClient(
            ILogger<GrpcOrderClient> logger,
            OrderService.OrderServiceClient client
        )
        {
            _logger = logger;
            _client = client;
        }

        public async Task<OrderResponse> GetOrder(GetOrderRequest request)
        {
            var response = await _client.GetOrderAsync(request);

            if (response == null)
            {
                throw new NotFoundException("No Order found");
            }

            return response;
        }
    }
}
