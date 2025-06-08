using CacheRedis.Cache;
using Shared.Protos.Resource;

namespace Business.BusinessServices.CourseBusiness
{
    public interface ICourseBusiness
    {
        Task<Course> GetCourseByIdAsync(int courseId);
        Task<List<Course>> GetAllCoursesAsync();
        Task<Course> CreateCourseAsync(CreateCourseRequest request);
        Task<Course> UpdateCourseAsync(UpdateCourseRequest request);
        Task DeleteCourseAsync(int id);
    }
}
