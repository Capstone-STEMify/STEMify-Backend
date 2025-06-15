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
            var request = new GetCourseRequest { Id = courseId };
            var response = await _courseClient.GetCourseAsync(request);

            return response;
        }

        public async Task<CourseResponse> CreateCourseAsync(CreateCourseRequest request)
        {
            var response = await _courseClient.CreateCourseAsync(request);

            return response;
        }

        public async Task<CourseResponse> UpdateCourseAsync(UpdateCourseRequest request)
        {
            var response = await _courseClient.UpdateCourseAsync(request);

            return response;
        }

        public async Task DeleteCourseAsync(int courseId)
        {
            var request = new DeleteCourseRequest { Id = courseId };

            await _courseClient.DeleteCourseAsync(request);
        }

        public async Task<CourseList> GetAllCoursesAsync()
        {
            var request = new Empty();
            var response = await _courseClient.ListCoursesAsync(request);

            return response;
        }

        public async Task<PagedCourseList> GetPagedCourseList(QueryCoursesRequest request)
        {
            var response = await _courseClient.QueryCoursesAsync(request);

            return response;
        }
    }
}