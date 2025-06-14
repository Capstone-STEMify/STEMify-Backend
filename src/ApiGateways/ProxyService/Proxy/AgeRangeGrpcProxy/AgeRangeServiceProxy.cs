using Google.Protobuf.WellKnownTypes;
using ProxyService.Proxy.Base;
using Shared.Protos.Resource;

namespace ProxyService.Proxy.AgeRangeGrpcProxy
{
    public class AgeRangeServiceProxy : BaseProxy, IAgeRangeServiceProxy
    {
        private readonly AgeRangeService.AgeRangeServiceClient _ageRangeClient;

        public AgeRangeServiceProxy(
            AgeRangeService.AgeRangeServiceClient ageRangeClient)
            : base(typeof(AgeRangeServiceProxy))
        {
            _ageRangeClient = ageRangeClient ?? throw new ArgumentNullException(nameof(ageRangeClient));
        }

        public async Task<AgeRangeResponse> GetAgeRangeByIdAsync(int AgeRangeId)
        {
            try
            {
                var request = new GetAgeRangeRequest { Id = AgeRangeId };
                var response = await _ageRangeClient.GetAgeRangeAsync(request);
                return response;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching AgeRange with ID {AgeRangeId}: {ex.Message}", ex);
            }
        }

        public async Task<AgeRangeResponse> CreateAgeRangeAsync(CreateAgeRangeRequest request)
        {
            try
            {
                var response = await _ageRangeClient.CreateAgeRangeAsync(request);
                return response;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error creating AgeRange: {ex.Message}", ex);
            }
        }

        public async Task<AgeRangeResponse> UpdateAgeRangeAsync(UpdateAgeRangeRequest request)
        {
            try
            {
                var response = await _ageRangeClient.UpdateAgeRangeAsync(request);
                return response;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating AgeRange: {ex.Message}", ex);
            }
        }

        public async Task DeleteAgeRangeAsync(int AgeRangeId)
        {
            try
            {
                var request = new DeleteAgeRangeRequest { Id = AgeRangeId };
                await _ageRangeClient.DeleteAgeRangeAsync(request);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting AgeRange with ID {AgeRangeId}: {ex.Message}", ex);
            }
        }

        public async Task<AgeRangeList> GetAllAgeRangesAsync()
        {
            try
            {
                var request = new Empty();
                var response = await _ageRangeClient.ListAgeRangesAsync(request);
                return response;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching all AgeRanges: {ex.Message}", ex);
            }
        }

        public async Task<PagedAgeRangeList> GetPagedAgeRangeList(QueryAgeRangesRequest request)
        {
            try
            {
                var response = await _ageRangeClient.QueryAgeRangesAsync(request);
                return response;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching paged AgeRanges: {ex.Message}", ex);
            }
        }
    }
}