using Shared.Protos.Resource;

namespace ProxyService.Proxy.QuizGrpcProxy
{
    public interface IQuizServiceProxy
    {
        Task<QuizResponse> GetQuizByIdAsync(int quizId);
        Task<QuizResponse> CreateQuizAsync(CreateQuizRequest request);
        Task<QuizResponse> UpdateQuizAsync(UpdateQuizRequest request);
        Task DeleteQuizAsync(int quizId);
        Task<QuizList> GetAllQuizzesAsync();
        Task<PagedQuizList> GetPagedQuizList(QueryQuizzesRequest request);
    }
}
