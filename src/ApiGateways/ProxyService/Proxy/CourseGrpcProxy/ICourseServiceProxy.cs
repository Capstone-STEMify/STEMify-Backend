using Shared.Protos.Resource;

namespace ProxyService.Proxy.CourseGrpcProxy
{
    public interface ICourseServiceProxy
    {
        Task<CourseResponse> GetCourseByIdAsync(int courseId);
        Task<CourseResponse> CreateCourseAsync(CreateCourseRequest request);
        Task<CourseResponse> UpdateCourseAsync(UpdateCourseRequest request);
        Task DeleteCourseAsync(int courseId);
        Task<CourseList> GetAllCoursesAsync();
        Task<PagedCourseList> GetPagedCourseList(QueryCoursesRequest request);
    }
}
