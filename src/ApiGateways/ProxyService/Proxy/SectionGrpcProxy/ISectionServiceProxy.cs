using Shared.Protos.Resource;

namespace ProxyService.Proxy.SectionGrpcProxy
{
    public interface ISectionServiceProxy
    {
        Task<SectionResponse> GetSectionByIdAsync(int sectionId);
        Task<SectionResponse> CreateSectionAsync(CreateSectionRequest request);
        Task<SectionResponse> UpdateSectionAsync(UpdateSectionRequest request);
        Task DeleteSectionAsync(int sectionId);
        Task<SectionList> GetAllSectionsAsync();
        Task<PagedSectionList> GetPagedSectionList(QuerySectionsRequest request);
        Task UpdateSectionsOrderAsync(UpdateSectionsOrderRequest request);
    }
}
