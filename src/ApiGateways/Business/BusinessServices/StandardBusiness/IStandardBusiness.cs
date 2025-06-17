using Business.Models.Standard;
using Infrastructure.Abstractions.Paging;

namespace Business.BusinessServices.StandardBusiness
{
    public interface IStandardBusiness
    {
        Task<StandardResponse> GetStandardByIdAsync(int standardId);
        Task<List<StandardResponse>> GetAllStandardsAsync();
        Task<StandardResponse> CreateStandardAsync(StandardCreateRequest request);
        Task<StandardResponse> UpdateStandardAsync(int id, StandardUpdateRequest request);
        Task DeleteStandardAsync(int id);
        Task<PageList<StandardResponse>> GetPagedStandardListAsync(StandardParams request);
    }
}
