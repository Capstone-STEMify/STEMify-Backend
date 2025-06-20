using Shared.Protos.Resource;

namespace ProxyService.Proxy.AnswerGrpcProxy
{
    public interface IAnswerServiceProxy
    {
        Task<AnswerResponse> GetAnswerByIdAsync(int answerId);
        Task<AnswerResponse> CreateAnswerAsync(CreateAnswerRequest request);
        Task<AnswerResponse> UpdateAnswerAsync(UpdateAnswerRequest request);
        Task DeleteAnswerAsync(int answerId);
        Task<AnswerList> GetAllAnswersAsync();
        Task<PagedAnswerList> GetPagedAnswerList(QueryAnswersRequest request);
    }
}
