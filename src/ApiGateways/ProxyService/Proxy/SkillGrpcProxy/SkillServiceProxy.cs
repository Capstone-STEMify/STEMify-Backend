using Google.Protobuf.WellKnownTypes;
using ProxyService.Proxy.Base;
using Shared.Protos.Resource;

namespace ProxyService.Proxy.SkillGrpcProxy
{
    public class SkillServiceProxy : BaseProxy, ISkillServiceProxy
    {
        private readonly SkillService.SkillServiceClient _skillClient;

        public SkillServiceProxy(
            SkillService.SkillServiceClient skillClient)
            : base(typeof(SkillServiceProxy))
        {
            _skillClient = skillClient ?? throw new ArgumentNullException(nameof(skillClient));
        }

        public async Task<SkillResponse> GetSkillByIdAsync(int skillId)
        {
            var request = new GetSkillRequest { Id = skillId };
            var response = await _skillClient.GetSkillAsync(request);

            return response;
        }

        public async Task<SkillResponse> CreateSkillAsync(CreateSkillRequest request)
        {
            var response = await _skillClient.CreateSkillAsync(request);

            return response;
        }

        public async Task<SkillResponse> UpdateSkillAsync(UpdateSkillRequest request)
        {
            var response = await _skillClient.UpdateSkillAsync(request);

            return response;
        }

        public async Task DeleteSkillAsync(int skillId)
        {
            var request = new DeleteSkillRequest { Id = skillId };

            await _skillClient.DeleteSkillAsync(request);
        }

        public async Task<SkillList> GetAllSkillsAsync()
        {
            var request = new Empty();
            var response = await _skillClient.ListSkillsAsync(request);

            return response;
        }

        public async Task<PagedSkillList> GetPagedSkillList(QuerySkillsRequest request)
        {
            var response = await _skillClient.QuerySkillsAsync(request);

            return response;
        }
    }
}