using Shared.Protos.Enrollment;

namespace Business.BusinessServices.EnrollmentBusiness
{
    public interface IEnrollmentBusiness
    {
        Task<GrpcEnrollmentResponse> CreateEnrollmentAsync(CreateEnrollmentRequest request);
        Task<bool> DeleteEnrollmentAsync(int id);
        Task<GrpcPagedEnrollmentsResponse> GetPagedEnrollmentList(GetEnrollmentsRequest request);
    }
}
