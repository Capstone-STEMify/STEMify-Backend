using Business.Extensions.Mapping;
using Business.Models.Enrollment;
using Caching.Cache;
using Infrastructure.Abstractions.Paging;
using Microsoft.Extensions.Logging;
using ProxyService.Proxy.EnrollmentGrpcProxy;

namespace Business.BusinessServices.EnrollmentBusiness
{
    public class EnrollmentBusiness : IEnrollmentBusiness
    {
        private readonly ICacheRedis _cache;
        private readonly IEnrollmentServiceProxy _enrollmentServiceProxy;
        private readonly ILogger<EnrollmentBusiness> _logger;

        public EnrollmentBusiness(
            ICacheRedis cache,
            IEnrollmentServiceProxy enrollmentServiceProxy,
            ILogger<EnrollmentBusiness> logger
        )
        {
            _cache = cache;
            _enrollmentServiceProxy = enrollmentServiceProxy;
            _logger = logger;
        }

        public async Task<EnrollmentResponse> CreateEnrollmentAsync(
            EnrollmentCreateRequest enrollmentCreate
        )
        {
            var request = enrollmentCreate.TocreateEnrollmentRequest();
            var result = await _enrollmentServiceProxy.CreateEnrollmentAsync(request);
            _logger.LogInformation("Created enrollment {EnrollmentId}.", result.Enrollment.Id);

            try
            {
                var cacheKey = $"{CacheKeys.Key_Classroom_By_Id}{result.Enrollment.ClassroomId}";
                await _cache.ClearAsync(cacheKey);
                _logger.LogInformation(
                    "Cleared cache for classroom {Id}.",
                    result.Enrollment.ClassroomId
                );
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Failed to clear cache for classroom {Id}.",
                    result.Enrollment.ClassroomId
                );
            }

            return result.Enrollment.ToEnrollmentResponse();
        }

        public async Task<bool> DeleteEnrollmentAsync(int id)
        {
            var result = await _enrollmentServiceProxy.DeleteEnrollmentAsync(id);
            _logger.LogInformation("Deleted course {CourseId} via gRPC.", id);
            try
            {
                var cacheKey = $"{CacheKeys.Key_Enrollment_By_Id}{id}";
                await _cache.ClearAsync(cacheKey);
                _logger.LogInformation("Cleared cache for enrollment {Id}.", id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to clear cache for enrollment {Id}.", id);
            }
            return result.Success;
        }

        public async Task<PageList<EnrollmentResponse>> GetPagedEnrollmentList(
            EnrollmentParams enrollmentParams
        )
        {
            var request = enrollmentParams.ToGetEnrollmentsRequest();
            var result = await _enrollmentServiceProxy.GetPagedEnrollmentsAsync(request);
            _logger.LogInformation(
                "Fetched paged enrollment list with {Count} enrollments.",
                result.TotalCount
            );

            return result.ToPagedEnrollmentResponse();
        }
    }
}
