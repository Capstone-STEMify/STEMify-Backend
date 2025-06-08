using Shared.Protos.Resource;

namespace Business.BusinessServices.SkillBusiness
{
    public interface ISkillBusiness
    {
        Task<Skill> GetSkillByIdAsync(int skillId);
        Task<List<Skill>> GetAllSkillsAsync();
        Task<Skill> CreateSkillAsync(CreateSkillRequest request);
        Task<Skill> UpdateSkillAsync(UpdateSkillRequest request);
        Task DeleteSkillAsync(int id);
    }
}
