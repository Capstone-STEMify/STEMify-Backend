using Business.Models.Skill;
using Infrastructure.Abstractions.Paging;

namespace Business.BusinessServices.SkillBusiness
{
    public interface ISkillBusiness
    {
        Task<SkillResponse> GetSkillByIdAsync(int skillId);
        Task<List<SkillResponse>> GetAllSkillsAsync();
        Task<SkillResponse> CreateSkillAsync(SkillCreateRequest request);
        Task<SkillResponse> UpdateSkillAsync(int id, SkillUpdateRequest request);
        Task DeleteSkillAsync(int id);
        Task<PageList<SkillResponse>> GetPagedSkillListAsync(SkillParams request);
    }
}
