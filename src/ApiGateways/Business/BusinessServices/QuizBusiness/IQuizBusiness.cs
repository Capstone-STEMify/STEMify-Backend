using Business.Models.Quiz;
using Infrastructure.Abstractions.Paging;

namespace Business.BusinessServices.QuizBusiness
{
    public interface IQuizBusiness
    {
        Task<QuizResponse> GetQuizByIdAsync(int quizId);
        Task<List<QuizResponse>> GetAllQuizzesAsync();
        Task<QuizResponse> CreateQuizAsync(QuizCreateRequest request);
        Task<QuizResponse> UpdateQuizAsync(int id, QuizUpdateRequest request);
        Task DeleteQuizAsync(int id);
        Task<PageList<QuizResponse>> GetPagedQuizListAsync(QuizParams request);
    }
}
