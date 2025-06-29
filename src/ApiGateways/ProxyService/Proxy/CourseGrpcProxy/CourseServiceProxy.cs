using Google.Protobuf.WellKnownTypes;
using Microsoft.Extensions.Logging;
using ProxyService.Proxy.Base;
using Shared.Protos.Resource;

namespace ProxyService.Proxy.CourseGrpcProxy
{
    public class CourseServiceProxy : BaseProxy, ICourseServiceProxy
    {
        private readonly CourseService.CourseServiceClient _courseClient;
        private readonly ILogger<CourseServiceProxy> _logger;

        public CourseServiceProxy(
            CourseService.CourseServiceClient courseClient,
            ILogger<CourseServiceProxy> logger)
            : base(typeof(CourseServiceProxy))
        {
            _courseClient = courseClient ?? throw new ArgumentNullException(nameof(courseClient));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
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
            try
            {
                _logger.LogInformation(
                    "🔍 Making gRPC call to QueryCoursesAsync - Search: '{Search}', PageNumber: {PageNumber}, PageSize: {PageSize}",
                    request.Search,
                    request.PageNumber,
                    request.PageSize
                );

                var response = await _courseClient.QueryCoursesAsync(request);

                _logger.LogInformation(
                    "✅ gRPC call completed successfully - TotalCount: {TotalCount}, Items: {ItemCount}",
                    response.TotalCount,
                    response.Courses.Count
                );

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "❌ gRPC call failed for QueryCoursesAsync - Search: '{Search}', PageNumber: {PageNumber}, Error: {ErrorMessage}",
                    request.Search,
                    request.PageNumber,
                    ex.Message
                );
                throw;
            }
        }
    }
}
