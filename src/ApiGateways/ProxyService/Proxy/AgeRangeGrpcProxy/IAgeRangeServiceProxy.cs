using Shared.Protos.Resource;

namespace ProxyService.Proxy.AgeRangeGrpcProxy
{
    public interface IAgeRangeServiceProxy
    {
        Task<AgeRange> GetAgeRangeByIdAsync(int ageRangeId);
        Task<AgeRange> CreateAgeRangeAsync(CreateAgeRangeRequest request);
        Task<AgeRange> UpdateAgeRangeAsync(UpdateAgeRangeRequest request);
        Task DeleteAgeRangeAsync(int ageRangeId);
        Task<List<AgeRange>> GetAllAgeRangesAsync();
    }
}
