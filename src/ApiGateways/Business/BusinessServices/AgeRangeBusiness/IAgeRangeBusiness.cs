using CacheRedis.Cache;
using Shared.Protos.Resource;

namespace Business.BusinessServices.AgeRangeBusiness
{
    public interface IAgeRangeBusiness
    {
        Task<AgeRangeResponse> GetAgeRangeByIdAsync(int ageRangeId);
        Task<AgeRangeList> GetAllAgeRangesAsync();
        Task<AgeRangeResponse> CreateAgeRangeAsync(CreateAgeRangeRequest request);
        Task<AgeRangeResponse> UpdateAgeRangeAsync(UpdateAgeRangeRequest request);
        Task DeleteAgeRangeAsync(int id);
        Task<PagedAgeRangeList> GetPagedAgeRangeListAsync(QueryAgeRangesRequest request);
    }
}
