using Google.Protobuf.WellKnownTypes;
using ProxyService.Proxy.Base;
using Shared.Protos.Resource;

namespace ProxyService.Proxy.SkillGrpcProxy
{
    public class SkillServiceProxy : BaseProxy, ISkillServiceProxy
    {
        private readonly SkillService.SkillServiceClient _skillClient;

        public SkillServiceProxy(
            SkillService.SkillServiceClient SkillClient)
            : base(typeof(SkillServiceProxy))
        {
            _skillClient = SkillClient ?? throw new ArgumentNullException(nameof(SkillClient));
        }

        public async Task<SkillResponse> GetSkillByIdAsync(int SkillId)
        {
            try
            {
                var request = new GetSkillRequest { Id = SkillId };
                var response = await _skillClient.GetSkillAsync(request);
                return response;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching Skill with ID {SkillId}: {ex.Message}", ex);
            }
        }

        public async Task<SkillResponse> CreateSkillAsync(CreateSkillRequest request)
        {
            try
            {
                var response = await _skillClient.CreateSkillAsync(request);
                return response;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error creating Skill: {ex.Message}", ex);
            }
        }

        public async Task<SkillResponse> UpdateSkillAsync(UpdateSkillRequest request)
        {
            try
            {
                var response = await _skillClient.UpdateSkillAsync(request);
                return response;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating Skill: {ex.Message}", ex);
            }
        }

        public async Task DeleteSkillAsync(int SkillId)
        {
            try
            {
                var request = new DeleteSkillRequest { Id = SkillId };
                await _skillClient.DeleteSkillAsync(request);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting Skill with ID {SkillId}: {ex.Message}", ex);
            }
        }

        public async Task<SkillList> GetAllSkillsAsync()
        {
            try
            {
                var request = new Empty();
                var response = await _skillClient.ListSkillsAsync(request);
                return response;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching all Skills: {ex.Message}", ex);
            }
        }

        public async Task<PagedSkillList> GetPagedSkillList(QuerySkillsRequest request)
        {
            try
            {
                var response = await _skillClient.QuerySkillsAsync(request);
                return response;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching paged Categories: {ex.Message}", ex);
            }
        }
    }
}