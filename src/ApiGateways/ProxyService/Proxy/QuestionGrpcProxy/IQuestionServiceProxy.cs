using Shared.Protos.Resource;

namespace ProxyService.Proxy.QuestionGrpcProxy
{
    public interface IQuestionServiceProxy
    {
        Task<QuestionResponse> GetQuestionByIdAsync(int questionId);
        Task<QuestionResponse> CreateQuestionAsync(CreateQuestionRequest request);
        Task<QuestionResponse> UpdateQuestionAsync(UpdateQuestionRequest request);
        Task DeleteQuestionAsync(int questionId);
        Task<QuestionList> GetAllQuestionsAsync();
        Task<PagedQuestionList> GetPagedQuestionList(QueryQuestionsRequest request);
    }
}
