using Business.Models.Enrollment;
using Infrastructure.Abstractions.Paging;

namespace Business.BusinessServices.EnrollmentBusiness
{
    public interface IEnrollmentBusiness
    {
        Task<EnrollmentResponse> CreateEnrollmentAsync(EnrollmentCreateRequest request);
        Task<bool> DeleteEnrollmentAsync(int id);
        Task<PageList<EnrollmentResponse>> GetPagedEnrollmentList(EnrollmentParams request);
    }
}
