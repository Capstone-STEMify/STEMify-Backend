using Shared.Protos.Resource;
using Google.Protobuf.WellKnownTypes;
using ProxyService.Proxy.Base;

namespace ProxyService.Proxy.CourseGrpcProxy
{
    public class CourseServiceProxy : BaseProxy, ICourseServiceProxy
    {
        private readonly CourseService.CourseServiceClient _CourseClient;

        public CourseServiceProxy(
            CourseService.CourseServiceClient CourseClient)
            : base(typeof(CourseServiceProxy))
        {
            _CourseClient = CourseClient ?? throw new ArgumentNullException(nameof(CourseClient));
        }

        public async Task<Course> GetCourseByIdAsync(int CourseId)
        {
            try
            {
                var request = new GetCourseRequest { Id = CourseId };
                var response = await _CourseClient.GetCourseAsync(request);
                return response;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching Course with ID {CourseId}: {ex.Message}", ex);
            }
        }

        public async Task<Course> CreateCourseAsync(CreateCourseRequest request)
        {
            try
            {
                var response = await _CourseClient.CreateCourseAsync(request);
                return response;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error creating Course: {ex.Message}", ex);
            }
        }

        public async Task<Course> UpdateCourseAsync(UpdateCourseRequest request)
        {
            try
            {
                var response = await _CourseClient.UpdateCourseAsync(request);
                return response;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating Course: {ex.Message}", ex);
            }
        }

        public async Task DeleteCourseAsync(int CourseId)
        {
            try
            {
                var request = new DeleteCourseRequest { Id = CourseId };
                await _CourseClient.DeleteCourseAsync(request);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting Course with ID {CourseId}: {ex.Message}", ex);
            }
        }

        public async Task<List<Course>> GetAllCoursesAsync()
        {
            try
            {
                var request = new Empty();
                var response = await _CourseClient.ListCoursesAsync(request);
                return response.Courses.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching all Courses: {ex.Message}", ex);
            }

        }
    }
}