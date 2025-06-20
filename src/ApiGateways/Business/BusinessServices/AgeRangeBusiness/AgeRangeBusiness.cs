using Business.Extensions.Mapping;
using Business.Models.AgeRange;
using CacheRedis.Cache;
using Infrastructure.Abstractions.Paging;
using Microsoft.Extensions.Logging;
using ProxyService.Proxy.AgeRangeGrpcProxy;

namespace Business.BusinessServices.AgeRangeBusiness
{
    public class AgeRangeBusiness : IAgeRangeBusiness
    {
        private readonly ICacheRedis _cache;
        private readonly IAgeRangeServiceProxy _ageRangeServiceProxy;
        private readonly ILogger<AgeRangeBusiness> _logger;

        public AgeRangeBusiness(
            ICacheRedis cache,
            IAgeRangeServiceProxy ageRangeServiceProxy,
            ILogger<AgeRangeBusiness> logger
        )
        {
            _cache = cache;
            _ageRangeServiceProxy = ageRangeServiceProxy;
            _logger = logger;
        }

        public async Task<AgeRangeResponse> GetAgeRangeByIdAsync(int id)
        {
            var cacheKey = $"{CacheKeys.Key_Age_Range_By_Id}{id}";
            AgeRangeResponse ageRange = null;

            try
            {
                ageRange = await _cache.GetAsync<AgeRangeResponse>(cacheKey);
                if (ageRange != null)
                {
                    _logger.LogInformation("Returned ageRange {AgeRangeId} from cache.", id);
                    return ageRange;
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Redis unavailable or failed on GetAsync for ageRange {AgeRangeId}.",
                    id
                );
            }
            var ageRangeGrpcResponse = await _ageRangeServiceProxy.GetAgeRangeByIdAsync(id);
            ageRange = ageRangeGrpcResponse.ToAgeRangeResponse();

            if (ageRange == null)
            {
                _logger.LogWarning("AgeRange {AgeRangeId} not found.", id);
                throw new Exception("AgeRange not found");
            }

            try
            {
                await _cache.SetAsync(cacheKey, ageRange, TimeSpan.FromDays(1));
                _logger.LogInformation("Cached ageRange {AgeRangeId}.", id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Failed to cache ageRange {AgeRangeId}. Continuing without caching.",
                    id
                );
            }

            return ageRange;
        }

        public async Task<List<AgeRangeResponse>> GetAllAgeRangesAsync()
        {
            try
            {
                var result = await _ageRangeServiceProxy.GetAllAgeRangesAsync();
                _logger.LogInformation(
                    "Fetched {Count} ageRanges from gRPC.",
                    result.AgeRanges.Count
                );

                if (result.AgeRanges.Count == 0)
                {
                    _logger.LogInformation("No ageRanges found.");
                    return new List<AgeRangeResponse>();
                }

                var ageRanges = result.AgeRanges.Select(c => c.ToAgeRangeResponse()).ToList();

                return ageRanges;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetAllAgeRangesAsync");
                throw;
            }
        }

        public async Task<AgeRangeResponse> CreateAgeRangeAsync(AgeRangeCreateRequest request)
        {
            try
            {
                _logger.LogInformation(
                    "Creating ageRange with label: {AgeRangeLabel}",
                    request.AgeRangeLabel
                );
                var ageRangeCreateRequest = request.ToCreateAgeRangeRequest();

                var result = await _ageRangeServiceProxy.CreateAgeRangeAsync(ageRangeCreateRequest);
                _logger.LogInformation("Created ageRange {AgeRangeId}.", result.Id);

                var response = result.ToAgeRangeResponse();

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CreateAgeRangeAsync");
                throw;
            }
        }

        public async Task<AgeRangeResponse> UpdateAgeRangeAsync(
            int id,
            AgeRangeUpdateRequest request
        )
        {
            var ageRangeUpdateRequest = request.ToUpdateAgeRangeRequest();
            ageRangeUpdateRequest.Id = id;

            var updatedAgeRange = await _ageRangeServiceProxy.UpdateAgeRangeAsync(
                ageRangeUpdateRequest
            );
            _logger.LogInformation("Updated ageRange {AgeRangeId} via gRPC.", updatedAgeRange.Id);

            try
            {
                var cacheKey = $"{CacheKeys.Key_Age_Range_By_Id}{updatedAgeRange.Id}";
                await _cache.SetAsync(cacheKey, updatedAgeRange, TimeSpan.FromDays(1));
                _logger.LogInformation(
                    "Updated cache for ageRange {AgeRangeId}.",
                    updatedAgeRange.Id
                );
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Failed to update cache for ageRange {AgeRangeId}.",
                    updatedAgeRange.Id
                );
            }

            var response = updatedAgeRange.ToAgeRangeResponse();

            return response;
        }

        public async Task DeleteAgeRangeAsync(int id)
        {
            await _ageRangeServiceProxy.DeleteAgeRangeAsync(id);
            _logger.LogInformation("Deleted ageRange {AgeRangeId} via gRPC.", id);

            try
            {
                var cacheKey = $"{CacheKeys.Key_Age_Range_By_Id}{id}";
                await _cache.ClearAsync(cacheKey);
                _logger.LogInformation("Cleared cache for ageRange {AgeRangeId}.", id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to clear cache for ageRange {AgeRangeId}.", id);
            }
        }

        public async Task<PageList<AgeRangeResponse>> GetPagedAgeRangeListAsync(
            AgeRangeParams request
        )
        {
            try
            {
                var pagedRequest = request.ToGetAgeRangesRequest();
                var result = await _ageRangeServiceProxy.GetPagedAgeRangeList(pagedRequest);
                _logger.LogInformation(
                    "Fetched paged ageRange list with {Count} ageRanges.",
                    result.TotalCount
                );

                return result.ToPagedAgeRangeResponse();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetPagedAgeRangeList");
                throw;
            }
        }
    }
}
