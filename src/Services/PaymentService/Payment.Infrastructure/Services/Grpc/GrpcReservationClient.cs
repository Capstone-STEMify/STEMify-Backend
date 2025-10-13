using Microsoft.Extensions.Logging;
using Payment.Application.Common.Interfaces.Grpc;
using Shared.Exceptions;
using Shared.Protos.Product;

namespace Payment.Infrastructure.Services.Grpc
{
    public class GrpcReservationClient : IGrpcReservationClient
    {
        private readonly ILogger<GrpcReservationClient> _logger;
        private readonly InventoryService.InventoryServiceClient _client;

        public GrpcReservationClient(
            ILogger<GrpcReservationClient> logger,
            InventoryService.InventoryServiceClient client
        )
        {
            _logger = logger;
            _client = client;
        }

        public async Task<ReserveInventoryDetail> GetReservation(GetReservationRequest request)
        {
            var response = await _client.GetReservationAsync(request);

            if (response == null)
            {
                throw new NotFoundException("No Reservation found");
            }

            return response;
        }
    }
}
