using CacheRedis.Cache;
using Shared.Protos.Resource;

namespace Business.BusinessServices.AgeRangeBusiness
{
    public interface IAgeRangeBusiness
    {
        Task<AgeRange> GetAgeRangeByIdAsync(int ageRangeId);
        Task<List<AgeRange>> GetAllAgeRangesAsync();
        Task<AgeRange> CreateAgeRangeAsync(CreateAgeRangeRequest request);
        Task<AgeRange> UpdateAgeRangeAsync(UpdateAgeRangeRequest request);
        Task DeleteAgeRangeAsync(int id);
    }
}
