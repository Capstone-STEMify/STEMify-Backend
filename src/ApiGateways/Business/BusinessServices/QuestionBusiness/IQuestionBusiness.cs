using Business.Models.Question;
using Infrastructure.Abstractions.Paging;

namespace Business.BusinessServices.QuestionBusiness
{
    public interface IQuestionBusiness
    {
        Task<QuestionResponse> GetQuestionByIdAsync(int questionId);
        Task<List<QuestionResponse>> GetAllQuestionsAsync();
        Task<QuestionResponse> CreateQuestionAsync(QuestionCreateRequest request);
        Task<QuestionResponse> UpdateQuestionAsync(int id, QuestionUpdateRequest request);
        Task DeleteQuestionAsync(int id);
        Task<PageList<QuestionResponse>> GetPagedQuestionListAsync(QuestionParams request);
    }
}
