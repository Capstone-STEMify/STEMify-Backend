using Shared.Protos.Resource;
using Google.Protobuf.WellKnownTypes;
using ProxyService.Proxy.Base;

namespace ProxyService.Proxy.SkillGrpcProxy
{
    public class SkillServiceProxy : BaseProxy, ISkillServiceProxy
    {
        private readonly SkillService.SkillServiceClient _SkillClient;

        public SkillServiceProxy(
            SkillService.SkillServiceClient SkillClient)
            : base(typeof(SkillServiceProxy))
        {
            _SkillClient = SkillClient ?? throw new ArgumentNullException(nameof(SkillClient));
        }

        public async Task<Skill> GetSkillByIdAsync(int SkillId)
        {
            try
            {
                var request = new GetSkillRequest { Id = SkillId };
                var response = await _SkillClient.GetSkillAsync(request);
                return response;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching Skill with ID {SkillId}: {ex.Message}", ex);
            }
        }

        public async Task<Skill> CreateSkillAsync(CreateSkillRequest request)
        {
            try
            {
                var response = await _SkillClient.CreateSkillAsync(request);
                return response;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error creating Skill: {ex.Message}", ex);
            }
        }

        public async Task<Skill> UpdateSkillAsync(UpdateSkillRequest request)
        {
            try
            {
                var response = await _SkillClient.UpdateSkillAsync(request);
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
                await _SkillClient.DeleteSkillAsync(request);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting Skill with ID {SkillId}: {ex.Message}", ex);
            }
        }

        public async Task<List<Skill>> GetAllSkillsAsync()
        {
            try
            {
                var request = new Empty();
                var response = await _SkillClient.ListSkillsAsync(request);
                return response.Skills.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching all Skills: {ex.Message}", ex);
            }
        }
    }
}