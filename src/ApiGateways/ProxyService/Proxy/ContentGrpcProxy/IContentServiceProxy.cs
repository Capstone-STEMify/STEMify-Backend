using Shared.Protos.Resource;

namespace ProxyService.Proxy.ContentGrpcProxy
{
    public interface IContentServiceProxy
    {
        Task<ContentResponse> GetContentByIdAsync(int contentId);
        Task<ContentResponse> CreateContentAsync(CreateContentRequest request);
        Task<ContentResponse> UpdateContentAsync(UpdateContentRequest request);
        Task DeleteContentAsync(int contentId);
        Task<ContentList> GetAllContentsAsync();
        Task<PagedContentList> GetPagedContentList(QueryContentsRequest request);
    }
}
