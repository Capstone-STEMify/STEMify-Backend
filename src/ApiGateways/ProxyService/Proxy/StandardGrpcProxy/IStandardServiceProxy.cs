using Shared.Protos.Resource;

namespace ProxyService.Proxy.StandardGrpcProxy
{
    public interface IStandardServiceProxy
    {
        Task<StandardResponse> GetStandardByIdAsync(int standardId);
        Task<StandardResponse> CreateStandardAsync(CreateStandardRequest request);
        Task<StandardResponse> UpdateStandardAsync(UpdateStandardRequest request);
        Task DeleteStandardAsync(int standardId);
        Task<StandardList> GetAllStandardsAsync();
        Task<PagedStandardList> GetPagedStandardList(QueryStandardsRequest request);
    }
}
