using Business.Extensions.Mapping;
using Business.Models.Skill;
using CacheRedis.Cache;
using Infrastructure.Abstractions.Paging;
using Microsoft.Extensions.Logging;
using ProxyService.Proxy.SkillGrpcProxy;

namespace Business.BusinessServices.SkillBusiness
{
    public class SkillBusiness : ISkillBusiness
    {
        private readonly ICacheRedis _cache;
        private readonly ISkillServiceProxy _skillServiceProxy;
        private readonly ILogger<SkillBusiness> _logger;

        public SkillBusiness(
            ICacheRedis cache,
            ISkillServiceProxy skillServiceProxy,
            ILogger<SkillBusiness> logger
        )
        {
            _cache = cache;
            _skillServiceProxy = skillServiceProxy;
            _logger = logger;
        }

        public async Task<SkillResponse> GetSkillByIdAsync(int id)
        {
            var cacheKey = $"{CacheKeys.Key_Skill_By_Id}{id}";
            SkillResponse skill = null;

            try
            {
                skill = await _cache.GetAsync<SkillResponse>(cacheKey);
                if (skill != null)
                {
                    _logger.LogInformation("Returned skill {SkillId} from cache.", id);
                    return skill;
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Redis unavailable or failed on GetAsync for skill {SkillId}.",
                    id
                );
            }
            var skillGrpcResponse = await _skillServiceProxy.GetSkillByIdAsync(id);
            skill = skillGrpcResponse.ToSkillResponse();

            if (skill == null)
            {
                _logger.LogWarning("Skill {SkillId} not found.", id);
                throw new Exception("Skill not found");
            }

            try
            {
                await _cache.SetAsync(cacheKey, skill, TimeSpan.FromDays(1));
                _logger.LogInformation("Cached skill {SkillId}.", id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Failed to cache skill {SkillId}. Continuing without caching.",
                    id
                );
            }

            return skill;
        }

        public async Task<List<SkillResponse>> GetAllSkillsAsync()
        {
            try
            {
                var result = await _skillServiceProxy.GetAllSkillsAsync();
                _logger.LogInformation("Fetched {Count} skills from gRPC.", result.Skills.Count);

                if (result.Skills.Count == 0)
                {
                    _logger.LogInformation("No skills found.");
                    return new List<SkillResponse>();
                }

                var skills = result.Skills.Select(c => c.ToSkillResponse()).ToList();

                return skills;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetAllSkillsAsync");
                throw;
            }
        }

        public async Task<SkillResponse> CreateSkillAsync(SkillCreateRequest request)
        {
            try
            {
                _logger.LogInformation("Creating skill with name: {SkillName}", request.SkillName);
                var skillCreateRequest = request.ToCreateSkillRequest();

                var result = await _skillServiceProxy.CreateSkillAsync(skillCreateRequest);
                _logger.LogInformation("Created skill {SkillId}.", result.Id);

                var response = result.ToSkillResponse();

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CreateSkillAsync");
                throw;
            }
        }

        public async Task<SkillResponse> UpdateSkillAsync(int id, SkillUpdateRequest request)
        {
            var skillUpdateRequest = request.ToUpdateSkillRequest();
            skillUpdateRequest.Id = id;

            var updatedSkill = await _skillServiceProxy.UpdateSkillAsync(skillUpdateRequest);
            _logger.LogInformation("Updated skill {SkillId} via gRPC.", updatedSkill.Id);

            try
            {
                var cacheKey = $"{CacheKeys.Key_Skill_By_Id}{updatedSkill.Id}";
                await _cache.SetAsync(cacheKey, updatedSkill, TimeSpan.FromDays(1));
                _logger.LogInformation("Updated cache for skill {SkillId}.", updatedSkill.Id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Failed to update cache for skill {SkillId}.",
                    updatedSkill.Id
                );
            }

            var response = updatedSkill.ToSkillResponse();

            return response;
        }

        public async Task DeleteSkillAsync(int id)
        {
            await _skillServiceProxy.DeleteSkillAsync(id);
            _logger.LogInformation("Deleted skill {SkillId} via gRPC.", id);

            try
            {
                var cacheKey = $"{CacheKeys.Key_Skill_By_Id}{id}";
                await _cache.ClearAsync(cacheKey);
                _logger.LogInformation("Cleared cache for skill {SkillId}.", id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to clear cache for skill {SkillId}.", id);
            }
        }

        public async Task<PageList<SkillResponse>> GetPagedSkillListAsync(SkillParams request)
        {
            try
            {
                var pagedRequest = request.ToGetSkillsRequest();
                var result = await _skillServiceProxy.GetPagedSkillList(pagedRequest);
                _logger.LogInformation(
                    "Fetched paged skill list with {Count} skills.",
                    result.TotalCount
                );

                return result.ToPagedSkillResponse();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetPagedSkillList");
                throw;
            }
        }
    }
}
