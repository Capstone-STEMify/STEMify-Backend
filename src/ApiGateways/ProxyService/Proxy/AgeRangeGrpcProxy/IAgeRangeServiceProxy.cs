using Shared.Protos.Resource;

namespace ProxyService.Proxy.AgeRangeGrpcProxy
{
    public interface IAgeRangeServiceProxy
    {
        Task<AgeRangeResponse> GetAgeRangeByIdAsync(int ageRangeId);
        Task<AgeRangeResponse> CreateAgeRangeAsync(CreateAgeRangeRequest request);
        Task<AgeRangeResponse> UpdateAgeRangeAsync(UpdateAgeRangeRequest request);
        Task DeleteAgeRangeAsync(int ageRangeId);
        Task<AgeRangeList> GetAllAgeRangesAsync();
        Task<PagedAgeRangeList> GetPagedAgeRangeList(QueryAgeRangesRequest request);
    }
}
