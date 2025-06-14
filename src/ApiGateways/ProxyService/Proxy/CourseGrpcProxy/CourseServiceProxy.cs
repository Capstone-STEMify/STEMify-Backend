using Google.Protobuf.WellKnownTypes;
using ProxyService.Proxy.Base;
using Shared.Protos.Resource;

namespace ProxyService.Proxy.CourseGrpcProxy
{
    public class CourseServiceProxy : BaseProxy, ICourseServiceProxy
    {
        private readonly CourseService.CourseServiceClient _courseClient;

        public CourseServiceProxy(
            CourseService.CourseServiceClient courseClient)
            : base(typeof(CourseServiceProxy))
        {
            _courseClient = courseClient ?? throw new ArgumentNullException(nameof(courseClient));
        }

        public async Task<CourseResponse> GetCourseByIdAsync(int courseId)
        {
            try
            {
                var request = new GetCourseRequest { Id = courseId };
                var response = await _courseClient.GetCourseAsync(request);
                return response;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching Course with ID {courseId}: {ex.Message}", ex);
            }
        }

        public async Task<CourseResponse> CreateCourseAsync(CreateCourseRequest request)
        {
            try
            {
                var response = await _courseClient.CreateCourseAsync(request);
                return response;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error creating Course: {ex.Message}", ex);
            }
        }

        public async Task<CourseResponse> UpdateCourseAsync(UpdateCourseRequest request)
        {
            try
            {
                var response = await _courseClient.UpdateCourseAsync(request);
                return response;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating Course: {ex.Message}", ex);
            }
        }

        public async Task DeleteCourseAsync(int courseId)
        {
            try
            {
                var request = new DeleteCourseRequest { Id = courseId };
                await _courseClient.DeleteCourseAsync(request);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting Course with ID {courseId}: {ex.Message}", ex);
            }
        }

        public async Task<CourseList> GetAllCoursesAsync()
        {
            try
            {
                var request = new Empty();
                var response = await _courseClient.ListCoursesAsync(request);
                return response;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching all Courses: {ex.Message}", ex);
            }
        }

        public async Task<PagedCourseList> GetPagedCourseList(QueryCoursesRequest request)
        {
            try
            {
                var response = await _courseClient.QueryCoursesAsync(request);
                return response;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching paged Course list: {ex.Message}", ex);
            }
        }
    }
}