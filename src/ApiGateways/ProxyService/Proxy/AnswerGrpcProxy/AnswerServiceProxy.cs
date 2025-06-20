using Google.Protobuf.WellKnownTypes;
using ProxyService.Proxy.Base;
using Shared.Protos.Resource;

namespace ProxyService.Proxy.AnswerGrpcProxy
{
    public class AnswerServiceProxy : BaseProxy, IAnswerServiceProxy
    {
        private readonly AnswerService.AnswerServiceClient _answerClient;

        public AnswerServiceProxy(
            AnswerService.AnswerServiceClient answerClient)
            : base(typeof(AnswerServiceProxy))
        {
            _answerClient = answerClient ?? throw new ArgumentNullException(nameof(answerClient));
        }

        public async Task<AnswerResponse> GetAnswerByIdAsync(int answerId)
        {
            var request = new GetAnswerRequest { Id = answerId };
            var response = await _answerClient.GetAnswerAsync(request);

            return response;
        }

        public async Task<AnswerResponse> CreateAnswerAsync(CreateAnswerRequest request)
        {
            var response = await _answerClient.CreateAnswerAsync(request);

            return response;
        }

        public async Task<AnswerResponse> UpdateAnswerAsync(UpdateAnswerRequest request)
        {
            var response = await _answerClient.UpdateAnswerAsync(request);

            return response;
        }

        public async Task DeleteAnswerAsync(int answerId)
        {
            var request = new DeleteAnswerRequest { Id = answerId };

            await _answerClient.DeleteAnswerAsync(request);
        }

        public async Task<AnswerList> GetAllAnswersAsync()
        {
            var request = new Empty();
            var response = await _answerClient.ListAnswersAsync(request);

            return response;
        }

        public async Task<PagedAnswerList> GetPagedAnswerList(QueryAnswersRequest request)
        {
            var response = await _answerClient.QueryAnswersAsync(request);

            return response;
        }
    }
}