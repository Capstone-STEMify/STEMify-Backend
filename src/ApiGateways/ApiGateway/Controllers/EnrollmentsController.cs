using Business.BusinessServices.EnrollmentBusiness;
using Business.Models.Enrollment;
using Infrastructure.Abstractions.Paging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.SeedWork;

namespace ApiGateway.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize]
    public class EnrollmentsController : ControllerBase
    {
        private readonly IEnrollmentBusiness _enrollmentBusiness;

        public EnrollmentsController(IEnrollmentBusiness enrollmentBusiness)
        {
            _enrollmentBusiness = enrollmentBusiness;
        }

        [HttpGet]
        public async Task<IActionResult> GetEnrollmentList(
            [FromQuery] EnrollmentParams enrollmentParams
        )
        {
            var enrollmentList = await _enrollmentBusiness.GetPagedEnrollmentList(enrollmentParams);
            return Ok(new ApiSuccessResult<PageList<EnrollmentResponse>>(enrollmentList));
        }

        [HttpPost]
        public async Task<IActionResult> CreateEnrollment(
            [FromBody] EnrollmentCreateRequest enrollmentCreate
        )
        {
            var enrollment = await _enrollmentBusiness.CreateEnrollmentAsync(enrollmentCreate);
            return Ok(
                new ApiSuccessResult<EnrollmentResponse>(
                    enrollment,
                    message: "Enrolled successfully"
                )
            );
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEnrollment(int id)
        {
            var result = await _enrollmentBusiness.DeleteEnrollmentAsync(id);
            if (!result)
                return BadRequest(new ApiErrorResult("Fail to unenroll"));
            return Ok(new ApiSuccessResult<string?>(null, message: "Unenrolled successfully"));
        }
    }
}
