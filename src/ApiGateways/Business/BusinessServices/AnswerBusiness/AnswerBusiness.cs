using Business.Extensions.Mapping;
using Business.Models.Answer;
using Caching.Cache;
using Infrastructure.Abstractions.Paging;
using Microsoft.Extensions.Logging;
using ProxyService.Proxy.AnswerGrpcProxy;

namespace Business.BusinessServices.AnswerBusiness
{
    public class AnswerBusiness : IAnswerBusiness
    {
        private readonly ICacheRedis _cache;
        private readonly IAnswerServiceProxy _answerServiceProxy;
        private readonly ILogger<AnswerBusiness> _logger;

        public AnswerBusiness(
            ICacheRedis cache,
            IAnswerServiceProxy answerServiceProxy,
            ILogger<AnswerBusiness> logger
        )
        {
            _cache = cache;
            _answerServiceProxy = answerServiceProxy;
            _logger = logger;
        }

        public async Task<AnswerResponse> GetAnswerByIdAsync(int id)
        {
            var cacheKey = $"{CacheKeys.Key_Answer_By_Id}{id}";
            AnswerResponse answer = null;

            try
            {
                answer = await _cache.GetAsync<AnswerResponse>(cacheKey);
                if (answer != null)
                {
                    _logger.LogInformation("Returned answer {AnswerId} from cache.", id);
                    return answer;
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Redis unavailable or failed on GetAsync for answer {AnswerId}.",
                    id
                );
            }
            var answerGrpcResponse = await _answerServiceProxy.GetAnswerByIdAsync(id);
            answer = answerGrpcResponse.ToAnswerResponse();

            if (answer == null)
            {
                _logger.LogWarning("Answer {AnswerId} not found.", id);
                throw new Exception("Answer not found");
            }

            try
            {
                await _cache.SetAsync(cacheKey, answer, TimeSpan.FromDays(1));
                _logger.LogInformation("Cached answer {AnswerId}.", id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Failed to cache answer {AnswerId}. Continuing without caching.",
                    id
                );
            }

            return answer;
        }

        public async Task<List<AnswerResponse>> GetAllAnswersAsync()
        {
            try
            {
                var result = await _answerServiceProxy.GetAllAnswersAsync();
                _logger.LogInformation("Fetched {Count} answers from gRPC.", result.Answers.Count);

                if (result.Answers.Count == 0)
                {
                    _logger.LogInformation("No answers found.");
                    return new List<AnswerResponse>();
                }

                var answers = result.Answers.Select(c => c.ToAnswerResponse()).ToList();

                return answers;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetAllAnswersAsync");
                throw;
            }
        }

        public async Task<AnswerResponse> CreateAnswerAsync(AnswerCreateRequest request)
        {
            try
            {
                _logger.LogInformation("Creating answer with Content: {Content}", request.Content);
                var answerCreateRequest = request.ToCreateAnswerRequest();

                var result = await _answerServiceProxy.CreateAnswerAsync(answerCreateRequest);
                _logger.LogInformation("Created answer {AnswerId}.", result.Id);

                var response = result.ToAnswerResponse();

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CreateAnswerAsync");
                throw;
            }
        }

        public async Task<AnswerResponse> UpdateAnswerAsync(int id, AnswerUpdateRequest request)
        {
            var answerUpdateRequest = request.ToUpdateAnswerRequest();
            answerUpdateRequest.Id = id;

            var updatedAnswer = await _answerServiceProxy.UpdateAnswerAsync(answerUpdateRequest);
            _logger.LogInformation("Updated answer {AnswerId} via gRPC.", updatedAnswer.Id);

            var response = updatedAnswer.ToAnswerResponse();
            try
            {
                var cacheKey = $"{CacheKeys.Key_Answer_By_Id}{updatedAnswer.Id}";
                await _cache.SetAsync(cacheKey, response, TimeSpan.FromDays(1));
                _logger.LogInformation("Updated cache for answer {AnswerId}.", updatedAnswer.Id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Failed to update cache for answer {AnswerId}.",
                    updatedAnswer.Id
                );
            }

            return response;
        }

        public async Task DeleteAnswerAsync(int id)
        {
            await _answerServiceProxy.DeleteAnswerAsync(id);
            _logger.LogInformation("Deleted answer {AnswerId} via gRPC.", id);

            try
            {
                var cacheKey = $"{CacheKeys.Key_Answer_By_Id}{id}";
                await _cache.ClearAsync(cacheKey);
                _logger.LogInformation("Cleared cache for answer {AnswerId}.", id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to clear cache for answer {AnswerId}.", id);
            }
        }

        public async Task<PageList<AnswerResponse>> GetPagedAnswerListAsync(AnswerParams request)
        {
            try
            {
                var pagedRequest = request.ToGetAnswersRequest();
                var result = await _answerServiceProxy.GetPagedAnswerList(pagedRequest);
                _logger.LogInformation(
                    "Fetched paged answer list with {Count} answers.",
                    result.TotalCount
                );

                return result.ToPagedAnswerResponse();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetPagedAnswerList");
                throw;
            }
        }
    }
}
