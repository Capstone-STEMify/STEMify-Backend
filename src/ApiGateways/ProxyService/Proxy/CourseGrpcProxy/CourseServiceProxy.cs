using System.Net.Http;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Microsoft.Extensions.Logging;
using ProxyService.Proxy.Base;
using Shared.Protos.Resource;

namespace ProxyService.Proxy.CourseGrpcProxy
{
    public class CourseServiceProxy : BaseProxy, ICourseServiceProxy
    {
        private readonly CourseService.CourseServiceClient _courseClient;
        private readonly ILogger<CourseServiceProxy> _logger;
        private readonly HttpClient _httpClient;

        public CourseServiceProxy(
            CourseService.CourseServiceClient courseClient,
            ILogger<CourseServiceProxy> logger,
            HttpClient httpClient
        )
            : base(typeof(CourseServiceProxy))
        {
            _courseClient = courseClient ?? throw new ArgumentNullException(nameof(courseClient));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        }

        public async Task<CourseResponse> GetCourseByIdAsync(int courseId)
        {
            try
            {
                _logger.LogInformation(
                    "🔍 Making gRPC call to GetCourseAsync - CourseId: {CourseId}",
                    courseId
                );

                var request = new GetCourseRequest { Id = courseId };
                var response = await _courseClient.GetCourseAsync(request);

                _logger.LogInformation(
                    "✅ GetCourseAsync completed successfully - CourseId: {CourseId}",
                    courseId
                );
                return response;
            }
            catch (RpcException ex)
            {
                _logger.LogError(
                    ex,
                    "❌ gRPC GetCourseAsync failed - CourseId: {CourseId}, Status: {StatusCode}, Detail: {Detail}",
                    courseId,
                    ex.Status.StatusCode,
                    ex.Status.Detail
                );
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "❌ Unexpected error in GetCourseAsync - CourseId: {CourseId}",
                    courseId
                );
                throw;
            }
        }

        public async Task<CourseResponse> CreateCourseAsync(CreateCourseRequest request)
        {
            try
            {
                _logger.LogInformation(
                    "🔍 Making gRPC call to CreateCourseAsync - Title: {Title}",
                    request.Title
                );

                var response = await _courseClient.CreateCourseAsync(request);

                _logger.LogInformation(
                    "✅ CreateCourseAsync completed successfully - CourseId: {CourseId}",
                    response.Id
                );
                return response;
            }
            catch (RpcException ex)
            {
                _logger.LogError(
                    ex,
                    "❌ gRPC CreateCourseAsync failed - Title: {Title}, Status: {StatusCode}, Detail: {Detail}",
                    request.Title,
                    ex.Status.StatusCode,
                    ex.Status.Detail
                );
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "❌ Unexpected error in CreateCourseAsync - Title: {Title}",
                    request.Title
                );
                throw;
            }
        }

        public async Task<CourseResponse> UpdateCourseAsync(UpdateCourseRequest request)
        {
            try
            {
                _logger.LogInformation(
                    "🔍 Making gRPC call to UpdateCourseAsync - CourseId: {CourseId}",
                    request.Id
                );

                var response = await _courseClient.UpdateCourseAsync(request);

                _logger.LogInformation(
                    "✅ UpdateCourseAsync completed successfully - CourseId: {CourseId}",
                    response.Id
                );
                return response;
            }
            catch (RpcException ex)
            {
                _logger.LogError(
                    ex,
                    "❌ gRPC UpdateCourseAsync failed - CourseId: {CourseId}, Status: {StatusCode}, Detail: {Detail}",
                    request.Id,
                    ex.Status.StatusCode,
                    ex.Status.Detail
                );
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "❌ Unexpected error in UpdateCourseAsync - CourseId: {CourseId}",
                    request.Id
                );
                throw;
            }
        }

        public async Task DeleteCourseAsync(int courseId)
        {
            try
            {
                _logger.LogInformation(
                    "🔍 Making gRPC call to DeleteCourseAsync - CourseId: {CourseId}",
                    courseId
                );

                var request = new DeleteCourseRequest { Id = courseId };
                await _courseClient.DeleteCourseAsync(request);

                _logger.LogInformation(
                    "✅ DeleteCourseAsync completed successfully - CourseId: {CourseId}",
                    courseId
                );
            }
            catch (RpcException ex)
            {
                _logger.LogError(
                    ex,
                    "❌ gRPC DeleteCourseAsync failed - CourseId: {CourseId}, Status: {StatusCode}, Detail: {Detail}",
                    courseId,
                    ex.Status.StatusCode,
                    ex.Status.Detail
                );
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "❌ Unexpected error in DeleteCourseAsync - CourseId: {CourseId}",
                    courseId
                );
                throw;
            }
        }

        public async Task<CourseList> GetAllCoursesAsync()
        {
            try
            {
                _logger.LogInformation("🔍 Making gRPC call to ListCoursesAsync");

                var request = new Empty();
                var response = await _courseClient.ListCoursesAsync(request);

                _logger.LogInformation(
                    "✅ ListCoursesAsync completed successfully - Count: {Count}",
                    response.Courses.Count
                );
                return response;
            }
            catch (RpcException ex)
            {
                _logger.LogError(
                    ex,
                    "❌ gRPC ListCoursesAsync failed - Status: {StatusCode}, Detail: {Detail}",
                    ex.Status.StatusCode,
                    ex.Status.Detail
                );
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Unexpected error in ListCoursesAsync");
                throw;
            }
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

                // 🔧 Validate request parameters to prevent serialization issues
                ValidateQueryCoursesRequest(request);

                // 🔧 Set default values for optional fields to prevent null reference issues
                var sanitizedRequest = SanitizeQueryCoursesRequest(request);

                _logger.LogInformation(
                    "📡 gRPC Request Details - Protocol: HTTP/2, ContentType: application/grpc"
                );

                var response = await _courseClient.QueryCoursesAsync(sanitizedRequest);

                _logger.LogInformation(
                    "✅ gRPC call completed successfully - TotalCount: {TotalCount}, Items: {ItemCount}",
                    response.TotalCount,
                    response.Courses.Count
                );

                return response;
            }
            catch (RpcException ex)
            {
                _logger.LogError(
                    ex,
                    "❌ gRPC call failed for QueryCoursesAsync - Search: '{Search}', PageNumber: {PageNumber}, Status: {StatusCode}, Detail: {Detail}",
                    request.Search,
                    request.PageNumber,
                    ex.Status.StatusCode,
                    ex.Status.Detail
                );

                // 🔧 Enhanced error handling for specific gRPC status codes
                switch (ex.Status.StatusCode)
                {
                    case StatusCode.Unavailable:
                        _logger.LogError(
                            "🔧 Service unavailable - Resource service may be down or unreachable"
                        );
                        throw new InvalidOperationException(
                            "Resource service is currently unavailable. Please try again later.",
                            ex
                        );

                    case StatusCode.DeadlineExceeded:
                        _logger.LogError(
                            "🔧 Request timeout - The operation took too long to complete"
                        );
                        throw new TimeoutException("The request timed out. Please try again.", ex);

                    case StatusCode.Internal:
                        _logger.LogError(
                            "🔧 Internal server error - Resource service encountered an error"
                        );
                        throw new InvalidOperationException(
                            "An internal error occurred in the Resource service.",
                            ex
                        );

                    case StatusCode.InvalidArgument:
                        _logger.LogError("🔧 Invalid argument - Request parameters are invalid");
                        throw new ArgumentException("Invalid request parameters.", ex);

                    default:
                        _logger.LogError(
                            "🔧 Unknown gRPC error - Status: {StatusCode}",
                            ex.Status.StatusCode
                        );
                        throw new InvalidOperationException(
                            $"gRPC call failed with status: {ex.Status.StatusCode}",
                            ex
                        );
                }
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(
                    ex,
                    "❌ HTTP request failed for QueryCoursesAsync - Network or connection issue"
                );
                throw new InvalidOperationException(
                    "Network connection failed. Please check your connection and try again.",
                    ex
                );
            }
            catch (TaskCanceledException ex)
            {
                _logger.LogError(
                    ex,
                    "❌ Request timeout for QueryCoursesAsync - Operation was cancelled"
                );
                throw new TimeoutException("The request was cancelled due to timeout.", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "❌ Unexpected error for QueryCoursesAsync - Search: '{Search}', PageNumber: {PageNumber}",
                    request.Search,
                    request.PageNumber
                );
                throw;
            }
        }

        /// <summary>
        /// Validates the QueryCoursesRequest to prevent serialization issues
        /// </summary>
        private void ValidateQueryCoursesRequest(QueryCoursesRequest request)
        {
            if (request == null)
                throw new ArgumentNullException(
                    nameof(request),
                    "QueryCoursesRequest cannot be null"
                );

            // Validate required fields
            if (request.PageNumber < 1)
            {
                _logger.LogWarning(
                    "⚠️ Invalid PageNumber: {PageNumber}, setting to 1",
                    request.PageNumber
                );
                request.PageNumber = 1;
            }

            if (request.PageSize < 1 || request.PageSize > 100)
            {
                _logger.LogWarning(
                    "⚠️ Invalid PageSize: {PageSize}, setting to 10",
                    request.PageSize
                );
                request.PageSize = 10;
            }

            // Validate string fields
            if (request.Search != null && request.Search.Length > 1000)
            {
                _logger.LogWarning(
                    "⚠️ Search string too long: {Length} characters, truncating",
                    request.Search.Length
                );
                request.Search = request.Search.Substring(0, 1000);
            }

            if (request.OrderBy != null && request.OrderBy.Length > 100)
            {
                _logger.LogWarning(
                    "⚠️ OrderBy string too long: {Length} characters, truncating",
                    request.OrderBy.Length
                );
                request.OrderBy = request.OrderBy.Substring(0, 100);
            }

            if (request.CreatedByUserId != null && request.CreatedByUserId.Length > 100)
            {
                _logger.LogWarning(
                    "⚠️ CreatedByUserId string too long: {Length} characters, truncating",
                    request.CreatedByUserId.Length
                );
                request.CreatedByUserId = request.CreatedByUserId.Substring(0, 100);
            }

            if (request.Status != null && request.Status.Length > 50)
            {
                _logger.LogWarning(
                    "⚠️ Status string too long: {Length} characters, truncating",
                    request.Status.Length
                );
                request.Status = request.Status.Substring(0, 50);
            }

            if (request.SortDirection != null && request.SortDirection.Length > 10)
            {
                _logger.LogWarning(
                    "⚠️ SortDirection string too long: {Length} characters, truncating",
                    request.SortDirection.Length
                );
                request.SortDirection = request.SortDirection.Substring(0, 10);
            }
        }

        /// <summary>
        /// Sanitizes the QueryCoursesRequest to ensure all optional fields have proper values
        /// </summary>
        private QueryCoursesRequest SanitizeQueryCoursesRequest(QueryCoursesRequest request)
        {
            return new QueryCoursesRequest
            {
                Search = request.Search ?? string.Empty,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                OrderBy = request.OrderBy ?? string.Empty,
                CreatedByUserId = request.CreatedByUserId ?? string.Empty,
                Status = request.Status ?? string.Empty,
                IsPublic = request.IsPublic,
                AgeRangeId = request.AgeRangeId,
                Duration = request.Duration,
                CategoryId = request.CategoryId,
                SkillId = request.SkillId,
                StandardId = request.StandardId,
                SortDirection = request.SortDirection ?? string.Empty,
            };
        }
    }
}
