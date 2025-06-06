using Shared.Protos.Resource;

namespace ProxyService.Proxy.SkillGrpcProxy
{
    public interface ISkillServiceProxy
    {
        Task<Skill> GetSkillByIdAsync(int skillId);
        Task<Skill> CreateSkillAsync(CreateSkillRequest request);
        Task<Skill> UpdateSkillAsync(UpdateSkillRequest request);
        Task DeleteSkillAsync(int skillId);
        Task<List<Skill>> GetAllSkillsAsync();
    }
}
