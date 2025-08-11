using Google.Protobuf.WellKnownTypes;
using ProxyService.Proxy.Base;
using Shared.Protos.Resource;

namespace ProxyService.Proxy.LessonGrpcProxy
{
    public class LessonServiceProxy : BaseProxy, ILessonServiceProxy
    {
        private readonly LessonService.LessonServiceClient _lessonClient;

        public LessonServiceProxy(LessonService.LessonServiceClient lessonClient)
            : base(typeof(LessonServiceProxy))
        {
            _lessonClient = lessonClient ?? throw new ArgumentNullException(nameof(lessonClient));
        }

        public async Task<LessonResponse> GetLessonByIdAsync(int lessonId)
        {
            var request = new GetLessonRequest { Id = lessonId };
            var response = await _lessonClient.GetLessonAsync(request);

            return response;
        }

        public async Task<LessonResponse> CreateLessonAsync(CreateLessonRequest request)
        {
            var response = await _lessonClient.CreateLessonAsync(request);

            return response;
        }

        public async Task<LessonResponse> UpdateLessonAsync(UpdateLessonRequest request)
        {
            var response = await _lessonClient.UpdateLessonAsync(request);

            return response;
        }

        public async Task DeleteLessonAsync(int lessonId)
        {
            var request = new DeleteLessonRequest { Id = lessonId };

            await _lessonClient.DeleteLessonAsync(request);
        }

        public async Task<LessonList> GetAllLessonsAsync()
        {
            var request = new Empty();
            var response = await _lessonClient.ListLessonsAsync(request);

            return response;
        }

        public async Task<PagedLessonList> GetPagedLessonList(QueryLessonsRequest request)
        {
            var response = await _lessonClient.QueryLessonsAsync(request);

            return response;
        }

        public async Task UpdateLessonsOrderAsync(UpdateLessonsOrderRequest request)
        {
            await _lessonClient.UpdateLessonsOrderAsync(request);
        }
    }
}
