using CacheRedis.Cache;
using Microsoft.Extensions.Logging;
using ProxyService.Proxy.SkillGrpcProxy;
using Shared.Protos.Resource;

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
            ILogger<SkillBusiness> logger)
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
                _logger.LogWarning(ex, "Redis unavailable or failed on GetAsync for skill {SkillId}.", id);
            }

            skill = await _skillServiceProxy.GetSkillByIdAsync(id);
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
                _logger.LogWarning(ex, "Failed to cache skill {SkillId}. Continuing without caching.", id);
            }

            return skill;
        }

        public async Task<SkillList> GetAllSkillsAsync()
        {
            try
            {
                var result = await _skillServiceProxy.GetAllSkillsAsync();
                _logger.LogInformation("Fetched {Count} skills from gRPC.", result.Skills.Count);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetAllSkillsAsync");
                throw;
            }
        }

        public async Task<SkillResponse> CreateSkillAsync(CreateSkillRequest request)
        {
            try
            {
                var result = await _skillServiceProxy.CreateSkillAsync(request);
                _logger.LogInformation("Created skill {SkillId}.", result.Id);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CreateSkillAsync");
                throw;
            }
        }

        public async Task<SkillResponse> UpdateSkillAsync(UpdateSkillRequest request)
        {
            var updatedSkill = await _skillServiceProxy.UpdateSkillAsync(request);
            _logger.LogInformation("Updated skill {SkillId} via gRPC.", updatedSkill.Id);

            try
            {
                var cacheKey = $"{CacheKeys.Key_Skill_By_Id}{updatedSkill.Id}";
                await _cache.SetAsync(cacheKey, updatedSkill, TimeSpan.FromDays(1));
                _logger.LogInformation("Updated cache for skill {SkillId}.", updatedSkill.Id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to update cache for skill {SkillId}.", updatedSkill.Id);
            }

            return updatedSkill;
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

        public async Task<PagedSkillList> GetPagedSkillListAsync(QuerySkillsRequest request)
        {
            try
            {
                var result = await _skillServiceProxy.GetPagedSkillList(request);
                _logger.LogInformation("Fetched {Count} categories with pagination from gRPC.", result.Skills.Count);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetPagedSkillListAsync");
                throw;
            }
        }
    }
}