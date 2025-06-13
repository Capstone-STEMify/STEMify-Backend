using Shared.Protos.Resource;
using Google.Protobuf.WellKnownTypes;
using ProxyService.Proxy.Base;

namespace ProxyService.Proxy.CourseGrpcProxy
{
    public class CourseServiceProxy : BaseProxy, ICourseServiceProxy
    {
        private readonly CourseService.CourseServiceClient _courseClient;

        public CourseServiceProxy(
            CourseService.CourseServiceClient CourseClient)
            : base(typeof(CourseServiceProxy))
        {
            _courseClient = CourseClient ?? throw new ArgumentNullException(nameof(CourseClient));
        }

        public async Task<CourseResponse> GetCourseByIdAsync(int CourseId)
        {
            try
            {
                var request = new GetCourseRequest { Id = CourseId };
                var response = await _courseClient.GetCourseAsync(request);
                return response;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching Course with ID {CourseId}: {ex.Message}", ex);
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

        public async Task DeleteCourseAsync(int CourseId)
        {
            try
            {
                var request = new DeleteCourseRequest { Id = CourseId };
                await _courseClient.DeleteCourseAsync(request);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting Course with ID {CourseId}: {ex.Message}", ex);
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
    }
}