using Google.Protobuf.WellKnownTypes;
using Microsoft.Extensions.Logging;
using ProxyService.Proxy.Base;
using Shared.Protos.Resource;

namespace ProxyService.Proxy.AgeRangeGrpcProxy
{
    public class AgeRangeServiceProxy : BaseProxy, IAgeRangeServiceProxy
    {
        private readonly AgeRangeService.AgeRangeServiceClient _ageRangeClient;
        private readonly ILogger<AgeRangeServiceProxy> _logger;

        public AgeRangeServiceProxy(
            AgeRangeService.AgeRangeServiceClient ageRangeClient,
            ILogger<AgeRangeServiceProxy> logger
        )
            : base(typeof(AgeRangeServiceProxy))
        {
            _ageRangeClient =
                ageRangeClient ?? throw new ArgumentNullException(nameof(ageRangeClient));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<AgeRangeResponse> GetAgeRangeByIdAsync(int ageRangeId)
        {
            var request = new GetAgeRangeRequest { Id = ageRangeId };
            var response = await _ageRangeClient.GetAgeRangeAsync(request);

            return response;
        }

        public async Task<AgeRangeResponse> CreateAgeRangeAsync(CreateAgeRangeRequest request)
        {
            var response = await _ageRangeClient.CreateAgeRangeAsync(request);

            return response;
        }

        public async Task<AgeRangeResponse> UpdateAgeRangeAsync(UpdateAgeRangeRequest request)
        {
            var response = await _ageRangeClient.UpdateAgeRangeAsync(request);

            return response;
        }

        public async Task DeleteAgeRangeAsync(int ageRangeId)
        {
            var request = new DeleteAgeRangeRequest { Id = ageRangeId };

            await _ageRangeClient.DeleteAgeRangeAsync(request);
        }

        public async Task<AgeRangeList> GetAllAgeRangesAsync()
        {
            var request = new Empty();
            var response = await _ageRangeClient.ListAgeRangesAsync(request);

            return response;
        }

        public async Task<PagedAgeRangeList> GetPagedAgeRangeList(QueryAgeRangesRequest request)
        {
            _logger.LogTrace(
                "📋 gRPC Request Details: {@Request}",
                new
                {
                    Search = request.Search ?? "NULL",
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize,
                    OrderBy = request.OrderBy ?? "NULL",
                    Age = request.Age ?? 0,
                }
            );
            var response = await _ageRangeClient.QueryAgeRangesAsync(request);

            return response;
        }
    }
}
