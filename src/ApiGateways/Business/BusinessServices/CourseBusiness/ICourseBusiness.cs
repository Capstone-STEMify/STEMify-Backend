using Shared.Protos.Resource;

namespace Business.BusinessServices.CourseBusiness
{
    public interface ICourseBusiness
    {
        Task<CourseResponse> GetCourseByIdAsync(int courseId);
        Task<CourseList> GetAllCoursesAsync();
        Task<CourseResponse> CreateCourseAsync(CreateCourseRequest request);
        Task<CourseResponse> UpdateCourseAsync(UpdateCourseRequest request);
        Task DeleteCourseAsync(int id);
        Task<PagedCourseList> GetPagedCourseList(QueryCoursesRequest request);
    }
}
