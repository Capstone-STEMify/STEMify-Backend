using Shared.Protos.Resource;

namespace ProxyService.Proxy.SkillGrpcProxy
{
    public interface ISkillServiceProxy
    {
        Task<SkillResponse> GetSkillByIdAsync(int skillId);
        Task<SkillResponse> CreateSkillAsync(CreateSkillRequest request);
        Task<SkillResponse> UpdateSkillAsync(UpdateSkillRequest request);
        Task DeleteSkillAsync(int skillId);
        Task<SkillList> GetAllSkillsAsync();
        Task<PagedSkillList> GetPagedSkillList(QuerySkillsRequest request);
    }
}
