using Shared.Protos.Resource;

namespace Business.BusinessServices.StandardBusiness
{
    public interface IStandardBusiness
    {
        Task<StandardResponse> GetStandardByIdAsync(int standardId);
        Task<StandardList> GetAllStandardsAsync();
        Task<StandardResponse> CreateStandardAsync(CreateStandardRequest request);
        Task<StandardResponse> UpdateStandardAsync(UpdateStandardRequest request);
        Task DeleteStandardAsync(int id);
        Task<PagedStandardList> GetPagedStandardListAsync(QueryStandardsRequest request);
    }
}
