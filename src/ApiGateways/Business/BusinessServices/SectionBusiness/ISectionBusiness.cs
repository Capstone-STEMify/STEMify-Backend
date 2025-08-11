using Business.Models.Section;
using Infrastructure.Abstractions.Paging;

namespace Business.BusinessServices.SectionBusiness
{
    public interface ISectionBusiness
    {
        Task<SectionResponse> GetSectionByIdAsync(int sectionId);
        Task<List<SectionResponse>> GetAllSectionsAsync();
        Task<SectionResponse> CreateSectionAsync(SectionCreateRequest request);
        Task<SectionResponse> UpdateSectionAsync(int id, SectionUpdateRequest request);
        Task DeleteSectionAsync(int id);
        Task<PageList<SectionResponse>> GetPagedSectionListAsync(SectionParams request);
        Task UpdateSectionsOrderAsync(int lessonId, IReadOnlyList<int> orderedSectionIds);
    }
}
