using Shared.Protos.Enrollment;

namespace ProxyService.Proxy.EnrollmentGrpcProxy
{
    public interface IEnrollmentServiceProxy
    {
        Task<GrpcPagedEnrollmentsResponse> GetPagedEnrollmentsAsync(GetEnrollmentsRequest request);
        Task<GrpcEnrollmentResponse> CreateEnrollmentAsync(CreateEnrollmentRequest request);
        Task<DeleteEnrollmentResponse> DeleteEnrollmentAsync(int enrollmentId);
    }
}
