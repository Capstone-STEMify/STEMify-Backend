using Shared.Protos.Resource;

namespace ProxyService.Proxy.StandardGrpcProxy
{
    public interface IStandardServiceProxy
    {
        Task<Standard> GetStandardByIdAsync(int standardId);
        Task<Standard> CreateStandardAsync(CreateStandardRequest request);
        Task<Standard> UpdateStandardAsync(UpdateStandardRequest request);
        Task DeleteStandardAsync(int standardId);
        Task<List<Standard>> GetAllStandardsAsync();
    }
}
