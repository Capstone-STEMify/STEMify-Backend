using ProxyService.Proxy.Base;
using Shared.Protos.Classroom;

namespace ProxyService.Proxy.StudentProgressProxy
{
    public class StudentProgressServiceProxy : BaseProxy, IStudentProgressServiceProxy
    {
        private readonly GrpcStudentProgress.GrpcStudentProgressClient _client;

        public StudentProgressServiceProxy(GrpcStudentProgress.GrpcStudentProgressClient client)
            : base(typeof(StudentProgressServiceProxy))
        {
            _client = client ?? throw new ArgumentNullException(nameof(client));
        }

        public async Task<GrpcPagedLessonProgressResponse> GetPagedLessonProgressAsync(
            GetLessonProgressRequest request
        )
        {
            var response = await _client.GetLessonProgressAsync(request);
            return response;
        }

        public async Task<GrpcPagedSectionProgressResponse> GetPagedSectionProgressAsync(
            GetSectionProgressRequest request
        )
        {
            var response = await _client.GetSectionProgressAsync(request);
            return response;
        }

        public async Task<GrpcLessonProgressResponse> UpdateLessonProgressAsync(
            UpdateLessonProgressRequest request
        )
        {
            var response = await _client.UpdateLessonProgressAsync(request);
            return response;
        }

        public async Task<GrpcSectionProgressResponse> UpdateSectionProgressAsync(
            UpdateSectionProgressRequest request
        )
        {
            var response = await _client.UpdateSectionProgressAsync(request);
            return response;
        }
    }
}
