using Google.Protobuf.WellKnownTypes;
using ProxyService.Proxy.Base;
using Shared.Protos.Resource;

namespace ProxyService.Proxy.AgeRangeGrpcProxy
{
    public class AgeRangeServiceProxy : BaseProxy, IAgeRangeServiceProxy
    {
        private readonly AgeRangeService.AgeRangeServiceClient _ageRangeClient;

        public AgeRangeServiceProxy(AgeRangeService.AgeRangeServiceClient ageRangeClient)
            : base(typeof(AgeRangeServiceProxy))
        {
            _ageRangeClient =
                ageRangeClient ?? throw new ArgumentNullException(nameof(ageRangeClient));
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
            var response = await _ageRangeClient.QueryAgeRangesAsync(request);

            return response;
        }
    }
}
