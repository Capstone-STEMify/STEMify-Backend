using Business.Models.Course;
using Infrastructure.Abstractions.Paging;

namespace Business.BusinessServices.CourseBusiness
{
    public interface ICourseBusiness
    {
        Task<CourseResponse> GetCourseByIdAsync(int courseId);
        Task<List<CourseResponse>> GetAllCoursesAsync();
        Task<CourseResponse> CreateCourseAsync(CourseCreateRequest request);
        Task<CourseResponse> UpdateCourseAsync(int id, CourseUpdateRequest request);
        Task DeleteCourseAsync(int id);
        Task<PageList<CourseResponse>> GetPagedCourseListAsync(CourseParams request);
    }
}
