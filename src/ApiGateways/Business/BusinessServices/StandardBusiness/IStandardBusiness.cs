using Shared.Protos.Resource;

namespace Business.BusinessServices.StandardBusiness
{
    public interface IStandardBusiness
    {
        Task<Standard> GetStandardByIdAsync(int standardId);
        Task<List<Standard>> GetAllStandardsAsync();
        Task<Standard> CreateStandardAsync(CreateStandardRequest request);
        Task<Standard> UpdateStandardAsync(UpdateStandardRequest request);
        Task DeleteStandardAsync(int id);
    }
}
