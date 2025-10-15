using Shared.Exceptions;
using Shared.Protos.Cart;

namespace Saga.Orchestrator.Services
{
    public interface IGrpcCartClient
    {
        Task<CartResponse> GetCartByUserIdAsync(string id);
        Task MarkCheckedOut(MarkCheckedOutRequest request);
    }


    public class GrpcCartClient : IGrpcCartClient
    {
        private readonly ILogger<GrpcCartClient> _logger;
        private readonly CartService.CartServiceClient _client;

        public GrpcCartClient(ILogger<GrpcCartClient> logger, CartService.CartServiceClient client)
        {
            _logger = logger;
            _client = client;
        }

        public async Task<CartResponse> GetCartByUserIdAsync(string id)
        {
            _logger.LogInformation("Calling GRPC Service to get user by id: {id}", id);

            var request = new GetCartRequest { UserId = id };
            var response = await _client.GetCartAsync(request);

            if (response == null)
            {
                _logger.LogWarning("No user found for id: {id}", id);
                throw new NotFoundException("No user found");
            }

            return response;
        }

        public async Task MarkCheckedOut(MarkCheckedOutRequest request)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }

            await _client.MarkCheckedOutAsync(request);
        }
    }
}
