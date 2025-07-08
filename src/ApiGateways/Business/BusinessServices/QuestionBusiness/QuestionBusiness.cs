using Business.Extensions.Mapping;
using Business.Models.Question;
using Caching.Cache;
using Infrastructure.Abstractions.Paging;
using Microsoft.Extensions.Logging;
using ProxyService.Proxy.QuestionGrpcProxy;

namespace Business.BusinessServices.QuestionBusiness
{
    public class QuestionBusiness : IQuestionBusiness
    {
        private readonly ICacheRedis _cache;
        private readonly IQuestionServiceProxy _questionServiceProxy;
        private readonly ILogger<QuestionBusiness> _logger;

        public QuestionBusiness(
            ICacheRedis cache,
            IQuestionServiceProxy questionServiceProxy,
            ILogger<QuestionBusiness> logger
        )
        {
            _cache = cache;
            _questionServiceProxy = questionServiceProxy;
            _logger = logger;
        }

        public async Task<QuestionResponse> GetQuestionByIdAsync(int id)
        {
            var cacheKey = $"{CacheKeys.Key_Question_By_Id}{id}";
            QuestionResponse question = null;

            try
            {
                question = await _cache.GetAsync<QuestionResponse>(cacheKey);
                if (question != null)
                {
                    _logger.LogInformation("Returned question {QuestionId} from cache.", id);
                    return question;
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Redis unavailable or failed on GetAsync for question {QuestionId}.",
                    id
                );
            }
            var questionGrpcResponse = await _questionServiceProxy.GetQuestionByIdAsync(id);
            question = questionGrpcResponse.ToQuestionResponse();

            if (question == null)
            {
                _logger.LogWarning("Question {QuestionId} not found.", id);
                throw new Exception("Question not found");
            }

            try
            {
                await _cache.SetAsync(cacheKey, question, TimeSpan.FromDays(1));
                _logger.LogInformation("Cached question {QuestionId}.", id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Failed to cache question {QuestionId}. Continuing without caching.",
                    id
                );
            }

            return question;
        }

        public async Task<List<QuestionResponse>> GetAllQuestionsAsync()
        {
            try
            {
                var result = await _questionServiceProxy.GetAllQuestionsAsync();
                _logger.LogInformation(
                    "Fetched {Count} questions from gRPC.",
                    result.Questions.Count
                );

                if (result.Questions.Count == 0)
                {
                    _logger.LogInformation("No questions found.");
                    return new List<QuestionResponse>();
                }

                var questions = result.Questions.Select(c => c.ToQuestionResponse()).ToList();

                return questions;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetAllQuestionsAsync");
                throw;
            }
        }

        public async Task<QuestionResponse> CreateQuestionAsync(QuestionCreateRequest request)
        {
            try
            {
                _logger.LogInformation(
                    "Creating question with Content: {Content}",
                    request.Content
                );
                var questionCreateRequest = request.ToCreateQuestionRequest();

                var result = await _questionServiceProxy.CreateQuestionAsync(questionCreateRequest);
                _logger.LogInformation("Created question {QuestionId}.", result.Id);

                var response = result.ToQuestionResponse();

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CreateQuestionAsync");
                throw;
            }
        }

        public async Task<QuestionResponse> UpdateQuestionAsync(
            int id,
            QuestionUpdateRequest request
        )
        {
            var questionUpdateRequest = request.ToUpdateQuestionRequest();
            questionUpdateRequest.Id = id;

            var updatedQuestion = await _questionServiceProxy.UpdateQuestionAsync(
                questionUpdateRequest
            );
            _logger.LogInformation("Updated question {QuestionId} via gRPC.", updatedQuestion.Id);

            var response = updatedQuestion.ToQuestionResponse();
            try
            {
                var cacheKey = $"{CacheKeys.Key_Question_By_Id}{updatedQuestion.Id}";
                await _cache.SetAsync(cacheKey, response, TimeSpan.FromDays(1));
                _logger.LogInformation(
                    "Updated cache for question {QuestionId}.",
                    updatedQuestion.Id
                );
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Failed to update cache for question {QuestionId}.",
                    updatedQuestion.Id
                );
            }

            return response;
        }

        public async Task DeleteQuestionAsync(int id)
        {
            await _questionServiceProxy.DeleteQuestionAsync(id);
            _logger.LogInformation("Deleted question {QuestionId} via gRPC.", id);

            try
            {
                var cacheKey = $"{CacheKeys.Key_Question_By_Id}{id}";
                await _cache.ClearAsync(cacheKey);
                _logger.LogInformation("Cleared cache for question {QuestionId}.", id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to clear cache for question {QuestionId}.", id);
            }
        }

        public async Task<PageList<QuestionResponse>> GetPagedQuestionListAsync(
            QuestionParams request
        )
        {
            try
            {
                var pagedRequest = request.ToGetQuestionsRequest();
                var result = await _questionServiceProxy.GetPagedQuestionList(pagedRequest);
                _logger.LogInformation(
                    "Fetched paged question list with {Count} questions.",
                    result.TotalCount
                );

                return result.ToPagedQuestionResponse();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetPagedQuestionList");
                throw;
            }
        }
    }
}
