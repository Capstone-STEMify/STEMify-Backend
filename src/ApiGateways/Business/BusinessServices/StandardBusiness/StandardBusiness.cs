using Business.Extensions.Mapping;
using Business.Models.Standard;
using CacheRedis.Cache;
using Infrastructure.Abstractions.Paging;
using Microsoft.Extensions.Logging;
using ProxyService.Proxy.StandardGrpcProxy;

namespace Business.BusinessServices.StandardBusiness
{
    public class StandardBusiness : IStandardBusiness
    {
        private readonly ICacheRedis _cache;
        private readonly IStandardServiceProxy _standardServiceProxy;
        private readonly ILogger<StandardBusiness> _logger;

        public StandardBusiness(
            ICacheRedis cache,
            IStandardServiceProxy standardServiceProxy,
            ILogger<StandardBusiness> logger
        )
        {
            _cache = cache;
            _standardServiceProxy = standardServiceProxy;
            _logger = logger;
        }

        public async Task<StandardResponse> GetStandardByIdAsync(int id)
        {
            var cacheKey = $"{CacheKeys.Key_Standard_By_Id}{id}";
            StandardResponse standard = null;

            try
            {
                standard = await _cache.GetAsync<StandardResponse>(cacheKey);
                if (standard != null)
                {
                    _logger.LogInformation("Returned standard {StandardId} from cache.", id);
                    return standard;
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Redis unavailable or failed on GetAsync for standard {StandardId}.",
                    id
                );
            }
            var standardGrpcResponse = await _standardServiceProxy.GetStandardByIdAsync(id);
            standard = standardGrpcResponse.ToStandardResponse();

            if (standard == null)
            {
                _logger.LogWarning("Standard {StandardId} not found.", id);
                throw new Exception("Standard not found");
            }

            try
            {
                await _cache.SetAsync(cacheKey, standard, TimeSpan.FromDays(1));
                _logger.LogInformation("Cached standard {StandardId}.", id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Failed to cache standard {StandardId}. Continuing without caching.",
                    id
                );
            }

            return standard;
        }

        public async Task<List<StandardResponse>> GetAllStandardsAsync()
        {
            try
            {
                var result = await _standardServiceProxy.GetAllStandardsAsync();
                _logger.LogInformation(
                    "Fetched {Count} standards from gRPC.",
                    result.Standards.Count
                );

                if (result.Standards.Count == 0)
                {
                    _logger.LogInformation("No standards found.");
                    return new List<StandardResponse>();
                }

                var standards = result.Standards.Select(c => c.ToStandardResponse()).ToList();

                return standards;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetAllStandardsAsync");
                throw;
            }
        }

        public async Task<StandardResponse> CreateStandardAsync(StandardCreateRequest request)
        {
            try
            {
                _logger.LogInformation(
                    "Creating standard with name: {StandardName}",
                    request.StandardName
                );
                var standardCreateRequest = request.ToCreateStandardRequest();

                var result = await _standardServiceProxy.CreateStandardAsync(standardCreateRequest);
                _logger.LogInformation("Created standard {StandardId}.", result.Id);

                var response = result.ToStandardResponse();

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CreateStandardAsync");
                throw;
            }
        }

        public async Task<StandardResponse> UpdateStandardAsync(
            int id,
            StandardUpdateRequest request
        )
        {
            var standardUpdateRequest = request.ToUpdateStandardRequest();
            standardUpdateRequest.Id = id;

            var updatedStandard = await _standardServiceProxy.UpdateStandardAsync(
                standardUpdateRequest
            );
            _logger.LogInformation("Updated standard {StandardId} via gRPC.", updatedStandard.Id);

            try
            {
                var cacheKey = $"{CacheKeys.Key_Standard_By_Id}{updatedStandard.Id}";
                await _cache.SetAsync(cacheKey, updatedStandard, TimeSpan.FromDays(1));
                _logger.LogInformation(
                    "Updated cache for standard {StandardId}.",
                    updatedStandard.Id
                );
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Failed to update cache for standard {StandardId}.",
                    updatedStandard.Id
                );
            }

            var response = updatedStandard.ToStandardResponse();

            return response;
        }

        public async Task DeleteStandardAsync(int id)
        {
            await _standardServiceProxy.DeleteStandardAsync(id);
            _logger.LogInformation("Deleted standard {StandardId} via gRPC.", id);

            try
            {
                var cacheKey = $"{CacheKeys.Key_Standard_By_Id}{id}";
                await _cache.ClearAsync(cacheKey);
                _logger.LogInformation("Cleared cache for standard {StandardId}.", id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to clear cache for standard {StandardId}.", id);
            }
        }

        public async Task<PageList<StandardResponse>> GetPagedStandardListAsync(
            StandardParams request
        )
        {
            try
            {
                var pagedRequest = request.ToGetStandardsRequest();
                var result = await _standardServiceProxy.GetPagedStandardList(pagedRequest);
                _logger.LogInformation(
                    "Fetched paged standard list with {Count} standards.",
                    result.TotalCount
                );

                return result.ToPagedStandardResponse();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetPagedStandardList");
                throw;
            }
        }
    }
}
