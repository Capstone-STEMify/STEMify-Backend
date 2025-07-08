using Business.Extensions.Mapping;
using Business.Models.Quiz;
using Caching.Cache;
using Infrastructure.Abstractions.Paging;
using Microsoft.Extensions.Logging;
using ProxyService.Proxy.QuizGrpcProxy;

namespace Business.BusinessServices.QuizBusiness
{
    public class QuizBusiness : IQuizBusiness
    {
        private readonly ICacheRedis _cache;
        private readonly IQuizServiceProxy _quizServiceProxy;
        private readonly ILogger<QuizBusiness> _logger;

        public QuizBusiness(
            ICacheRedis cache,
            IQuizServiceProxy quizServiceProxy,
            ILogger<QuizBusiness> logger
        )
        {
            _cache = cache;
            _quizServiceProxy = quizServiceProxy;
            _logger = logger;
        }

        public async Task<QuizResponse> GetQuizByIdAsync(int id)
        {
            var cacheKey = $"{CacheKeys.Key_Quiz_By_Id}{id}";
            QuizResponse quiz = null;

            try
            {
                quiz = await _cache.GetAsync<QuizResponse>(cacheKey);
                if (quiz != null)
                {
                    _logger.LogInformation("Returned quiz {QuizId} from cache.", id);
                    return quiz;
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Redis unavailable or failed on GetAsync for quiz {QuizId}.",
                    id
                );
            }
            var quizGrpcResponse = await _quizServiceProxy.GetQuizByIdAsync(id);
            quiz = quizGrpcResponse.ToQuizResponse();

            if (quiz == null)
            {
                _logger.LogWarning("Quiz {QuizId} not found.", id);
                throw new Exception("Quiz not found");
            }

            try
            {
                await _cache.SetAsync(cacheKey, quiz, TimeSpan.FromDays(1));
                _logger.LogInformation("Cached quiz {QuizId}.", id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Failed to cache quiz {QuizId}. Continuing without caching.",
                    id
                );
            }

            return quiz;
        }

        public async Task<List<QuizResponse>> GetAllQuizzesAsync()
        {
            try
            {
                var result = await _quizServiceProxy.GetAllQuizzesAsync();
                _logger.LogInformation("Fetched {Count} quizzes from gRPC.", result.Quizzes.Count);

                if (result.Quizzes.Count == 0)
                {
                    _logger.LogInformation("No quizzes found.");
                    return new List<QuizResponse>();
                }

                var quizzes = result.Quizzes.Select(c => c.ToQuizResponse()).ToList();

                return quizzes;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetAllQuizzesAsync");
                throw;
            }
        }

        public async Task<QuizResponse> CreateQuizAsync(QuizCreateRequest request)
        {
            try
            {
                _logger.LogInformation("Creating quiz with title: {Title}", request.Title);
                var quizCreateRequest = request.ToCreateQuizRequest();

                var result = await _quizServiceProxy.CreateQuizAsync(quizCreateRequest);
                _logger.LogInformation("Created quiz {QuizId}.", result.Id);

                var response = result.ToQuizResponse();

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CreateQuizAsync");
                throw;
            }
        }

        public async Task<QuizResponse> UpdateQuizAsync(int id, QuizUpdateRequest request)
        {
            var quizUpdateRequest = request.ToUpdateQuizRequest();
            quizUpdateRequest.Id = id;

            var updatedQuiz = await _quizServiceProxy.UpdateQuizAsync(quizUpdateRequest);
            _logger.LogInformation("Updated quiz {QuizId} via gRPC.", updatedQuiz.Id);

            var response = updatedQuiz.ToQuizResponse();
            try
            {
                var cacheKey = $"{CacheKeys.Key_Quiz_By_Id}{updatedQuiz.Id}";
                await _cache.SetAsync(cacheKey, response, TimeSpan.FromDays(1));
                _logger.LogInformation("Updated cache for quiz {QuizId}.", updatedQuiz.Id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to update cache for quiz {QuizId}.", updatedQuiz.Id);
            }

            return response;
        }

        public async Task DeleteQuizAsync(int id)
        {
            await _quizServiceProxy.DeleteQuizAsync(id);
            _logger.LogInformation("Deleted quiz {QuizId} via gRPC.", id);

            try
            {
                var cacheKey = $"{CacheKeys.Key_Quiz_By_Id}{id}";
                await _cache.ClearAsync(cacheKey);
                _logger.LogInformation("Cleared cache for quiz {QuizId}.", id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to clear cache for quiz {QuizId}.", id);
            }
        }

        public async Task<PageList<QuizResponse>> GetPagedQuizListAsync(QuizParams request)
        {
            try
            {
                var pagedRequest = request.ToGetQuizzesRequest();
                var result = await _quizServiceProxy.GetPagedQuizList(pagedRequest);
                _logger.LogInformation(
                    "Fetched paged quiz list with {Count} quizzes.",
                    result.TotalCount
                );

                return result.ToPagedQuizResponse();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetPagedQuizList");
                throw;
            }
        }
    }
}
