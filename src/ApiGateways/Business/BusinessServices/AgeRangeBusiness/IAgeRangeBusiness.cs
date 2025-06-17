using Business.Models.AgeRange;
using Infrastructure.Abstractions.Paging;

namespace Business.BusinessServices.AgeRangeBusiness
{
    public interface IAgeRangeBusiness
    {
        Task<AgeRangeResponse> GetAgeRangeByIdAsync(int ageRangeId);
        Task<List<AgeRangeResponse>> GetAllAgeRangesAsync();
        Task<AgeRangeResponse> CreateAgeRangeAsync(AgeRangeCreateRequest request);
        Task<AgeRangeResponse> UpdateAgeRangeAsync(int id, AgeRangeUpdateRequest request);
        Task DeleteAgeRangeAsync(int id);
        Task<PageList<AgeRangeResponse>> GetPagedAgeRangeListAsync(AgeRangeParams request);
    }
}
