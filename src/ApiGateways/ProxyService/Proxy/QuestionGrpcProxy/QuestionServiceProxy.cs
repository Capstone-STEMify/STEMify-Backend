using Google.Protobuf.WellKnownTypes;
using ProxyService.Proxy.Base;
using Shared.Protos.Resource;

namespace ProxyService.Proxy.QuestionGrpcProxy
{
    public class QuestionServiceProxy : BaseProxy, IQuestionServiceProxy
    {
        private readonly QuestionService.QuestionServiceClient _questionClient;

        public QuestionServiceProxy(QuestionService.QuestionServiceClient questionClient)
            : base(typeof(QuestionServiceProxy))
        {
            _questionClient =
                questionClient ?? throw new ArgumentNullException(nameof(questionClient));
        }

        public async Task<QuestionResponse> GetQuestionByIdAsync(int questionId)
        {
            var request = new GetQuestionRequest { Id = questionId };
            var response = await _questionClient.GetQuestionAsync(request);

            return response;
        }

        public async Task<QuestionResponse> CreateQuestionAsync(CreateQuestionRequest request)
        {
            var response = await _questionClient.CreateQuestionAsync(request);

            return response;
        }

        public async Task<QuestionResponse> UpdateQuestionAsync(UpdateQuestionRequest request)
        {
            var response = await _questionClient.UpdateQuestionAsync(request);

            return response;
        }

        public async Task DeleteQuestionAsync(int questionId)
        {
            var request = new DeleteQuestionRequest { Id = questionId };

            await _questionClient.DeleteQuestionAsync(request);
        }

        public async Task<QuestionList> GetAllQuestionsAsync()
        {
            var request = new Empty();
            var response = await _questionClient.ListQuestionsAsync(request);

            return response;
        }

        public async Task<PagedQuestionList> GetPagedQuestionList(QueryQuestionsRequest request)
        {
            var response = await _questionClient.QueryQuestionsAsync(request);

            return response;
        }
    }
}
