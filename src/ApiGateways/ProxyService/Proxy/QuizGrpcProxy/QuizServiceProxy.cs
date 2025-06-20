using Google.Protobuf.WellKnownTypes;
using ProxyService.Proxy.Base;
using Shared.Protos.Resource;

namespace ProxyService.Proxy.QuizGrpcProxy
{
    public class QuizServiceProxy : BaseProxy, IQuizServiceProxy
    {
        private readonly QuizService.QuizServiceClient _quizClient;

        public QuizServiceProxy(
            QuizService.QuizServiceClient quizClient)
            : base(typeof(QuizServiceProxy))
        {
            _quizClient = quizClient ?? throw new ArgumentNullException(nameof(quizClient));
        }

        public async Task<QuizResponse> GetQuizByIdAsync(int quizId)
        {
            var request = new GetQuizRequest { Id = quizId };
            var response = await _quizClient.GetQuizAsync(request);

            return response;
        }

        public async Task<QuizResponse> CreateQuizAsync(CreateQuizRequest request)
        {
            var response = await _quizClient.CreateQuizAsync(request);

            return response;
        }

        public async Task<QuizResponse> UpdateQuizAsync(UpdateQuizRequest request)
        {
            var response = await _quizClient.UpdateQuizAsync(request);

            return response;
        }

        public async Task DeleteQuizAsync(int quizId)
        {
            var request = new DeleteQuizRequest { Id = quizId };

            await _quizClient.DeleteQuizAsync(request);
        }

        public async Task<QuizList> GetAllQuizzesAsync()
        {
            var request = new Empty();
            var response = await _quizClient.ListQuizzesAsync(request);

            return response;
        }

        public async Task<PagedQuizList> GetPagedQuizList(QueryQuizzesRequest request)
        {
            var response = await _quizClient.QueryQuizzesAsync(request);

            return response;
        }
    }
}