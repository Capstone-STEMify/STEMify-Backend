using Business.Models.Answer;
using Infrastructure.Abstractions.Paging;

namespace Business.BusinessServices.AnswerBusiness
{
    public interface IAnswerBusiness
    {
        Task<AnswerResponse> GetAnswerByIdAsync(int answerId);
        Task<List<AnswerResponse>> GetAllAnswersAsync();
        Task<AnswerResponse> CreateAnswerAsync(AnswerCreateRequest request);
        Task<AnswerResponse> UpdateAnswerAsync(int id, AnswerUpdateRequest request);
        Task DeleteAnswerAsync(int id);
        Task<PageList<AnswerResponse>> GetPagedAnswerListAsync(AnswerParams request);
    }
}
