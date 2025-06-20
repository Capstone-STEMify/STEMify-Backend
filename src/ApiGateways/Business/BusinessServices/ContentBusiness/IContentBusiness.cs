using Business.Models.Content;
using Infrastructure.Abstractions.Paging;

namespace Business.BusinessServices.ContentBusiness
{
    public interface IContentBusiness
    {
        Task<ContentResponse> GetContentByIdAsync(int contentId);
        Task<List<ContentResponse>> GetAllContentsAsync();
        Task<ContentResponse> CreateContentAsync(ContentCreateRequest request);
        Task<ContentResponse> UpdateContentAsync(int id, ContentUpdateRequest request);
        Task DeleteContentAsync(int id);
        Task<PageList<ContentResponse>> GetPagedContentListAsync(ContentParams request);
    }
}
