using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using ServiceStack;

namespace Caching.Cache
{
    public class CacheRedis : ICacheRedis
    {
        private readonly IDistributedCache _distributedCache;
        private readonly ILogger<CacheRedis> _logger;

        public CacheRedis(IDistributedCache distributedCache, ILogger<CacheRedis> logger)
        {
            _distributedCache = distributedCache;
            _logger = logger;
        }

        public async Task<string> GetAsync(string cacheKey)
        {
            try
            {
                var json = await _distributedCache.GetStringAsync(cacheKey);
                return string.IsNullOrEmpty(json) ? null : json;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Redis GET failed for key {CacheKey}. Returning null.", cacheKey);
                return null;
            }
        }

        public async Task<T> GetAsync<T>(string cacheKey)
        {
            try
            {
                var json = await _distributedCache.GetStringAsync(cacheKey);
                if (json != null && !string.IsNullOrEmpty(json))
                {
                    try
                    {
                        return json.FromJson<T>();
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Failed to deserialize cached value for key {CacheKey}", cacheKey);
                        return default(T);
                    }
                }
                return default(T);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Redis GET failed for key {CacheKey}. Returning default.", cacheKey);
                return default(T);
            }
        }

        public async Task SetAsync(string cacheKey, object response, TimeSpan timeLive)
        {
            if (response == null)
            {
                return;
            }

            try
            {
                var json = response.ToJson();
                await _distributedCache.SetStringAsync(
                    cacheKey,
                    json,
                    new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = timeLive }
                );
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Redis SET failed for key {CacheKey}. Continuing without cache.", cacheKey);
            }
        }

        public async Task IncreaseIntAsync(string cacheKey, TimeSpan timeLive)
        {
            try
            {
                var json = await _distributedCache.GetStringAsync(cacheKey);
                if (json == null || string.IsNullOrEmpty(json))
                {
                    await SetAsync(cacheKey, 1, timeLive);
                    return;
                }
                var totalCount = int.Parse(json);
                await SetAsync(cacheKey, totalCount + 1, timeLive);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Redis INCREASE failed for key {CacheKey}. Skipping operation.", cacheKey);
            }
        }

        public async Task ClearAsync(string cacheKey)
        {
            try
            {
                await _distributedCache.RemoveAsync(cacheKey);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Redis CLEAR failed for key {CacheKey}. Skipping operation.", cacheKey);
            }
        }

        public string Get(string cacheKey)
        {
            try
            {
                var json = _distributedCache.GetString(cacheKey);
                return string.IsNullOrEmpty(json) ? null : json;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Redis GET (sync) failed for key {CacheKey}. Returning null.", cacheKey);
                return null;
            }
        }

        public T Get<T>(string cacheKey)
        {
            try
            {
                var json = _distributedCache.GetString(cacheKey);
                if (json != null && !string.IsNullOrEmpty(json))
                {
                    try
                    {
                        return json.FromJson<T>();
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Failed to deserialize cached value for key {CacheKey}", cacheKey);
                        return default(T);
                    }
                }
                return default(T);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Redis GET (sync) failed for key {CacheKey}. Returning default.", cacheKey);
                return default(T);
            }
        }

        public void Set(string cacheKey, object response, TimeSpan timeLive)
        {
            if (response == null)
            {
                return;
            }

            try
            {
                var json = response.ToJson();
                _distributedCache.SetString(
                    cacheKey,
                    json,
                    new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = timeLive }
                );
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Redis SET (sync) failed for key {CacheKey}. Continuing without cache.", cacheKey);
            }
        }

        public void Clear(string cacheKey)
        {
            try
            {
                _distributedCache.Remove(cacheKey);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Redis CLEAR (sync) failed for key {CacheKey}. Skipping operation.", cacheKey);
            }
        }
    }
}