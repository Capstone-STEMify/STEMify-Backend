using Shared.Protos.Resource;

namespace Business.BusinessServices.SkillBusiness
{
    public interface ISkillBusiness
    {
        Task<SkillResponse> GetSkillByIdAsync(int skillId);
        Task<SkillList> GetAllSkillsAsync();
        Task<SkillResponse> CreateSkillAsync(CreateSkillRequest request);
        Task<SkillResponse> UpdateSkillAsync(UpdateSkillRequest request);
        Task DeleteSkillAsync(int id);
        Task<PagedSkillList> GetPagedSkillListAsync(QuerySkillsRequest request);
    }
}
