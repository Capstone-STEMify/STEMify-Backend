using Shared.Protos.Classroom;

namespace ProxyService.Proxy.StudentProgressProxy
{
    public interface IStudentProgressServiceProxy
    {
        Task<GrpcPagedLessonProgressResponse> GetPagedLessonProgressAsync(
            GetLessonProgressRequest request
        );
        Task<GrpcPagedSectionProgressResponse> GetPagedSectionProgressAsync(
            GetSectionProgressRequest request
        );
        Task<GrpcLessonProgressResponse> UpdateLessonProgressAsync(
            UpdateLessonProgressRequest request
        );
        Task<GrpcSectionProgressResponse> UpdateSectionProgressAsync(
            UpdateSectionProgressRequest request
        );
    }
}
