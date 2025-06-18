using ProxyService.Proxy.Base;
using Shared.Protos.Enrollment;

namespace ProxyService.Proxy.EnrollmentGrpcProxy
{
    public class EnrollmentServiceProxy : BaseProxy, IEnrollmentServiceProxy
    {
        private readonly GrpcEnrollment.GrpcEnrollmentClient _client;

        public EnrollmentServiceProxy(GrpcEnrollment.GrpcEnrollmentClient client)
            : base(typeof(EnrollmentServiceProxy))
        {
            _client = client ?? throw new ArgumentNullException(nameof(client));
        }

        public async Task<GrpcEnrollmentResponse> CreateEnrollmentAsync(
            CreateEnrollmentRequest request
        )
        {
            var response = await _client.CreateEnrollmentAsync(request);
            return response;
        }

        public async Task<DeleteEnrollmentResponse> DeleteEnrollmentAsync(int enrollmentId)
        {
            return (
                await _client.DeleteEnrollmentAsync(
                    new DeleteEnrollmentRequest { Id = enrollmentId }
                )
            );
        }

        public async Task<GrpcPagedEnrollmentsResponse> GetPagedEnrollmentsAsync(
            GetEnrollmentsRequest request
        )
        {
            var response = await _client.GetPagedEnrollmentsAsync(request);
            return response;
        }
    }
}
