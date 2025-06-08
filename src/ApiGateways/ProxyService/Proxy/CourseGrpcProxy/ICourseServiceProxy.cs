using Shared.Protos.Resource;

namespace ProxyService.Proxy.CourseGrpcProxy
{
    public interface ICourseServiceProxy
    {
        Task<Course> GetCourseByIdAsync(int courseId);
        Task<Course> CreateCourseAsync(CreateCourseRequest request);
        Task<Course> UpdateCourseAsync(UpdateCourseRequest request);
        Task DeleteCourseAsync(int courseId);
        Task<List<Course>> GetAllCoursesAsync();
    }
}
