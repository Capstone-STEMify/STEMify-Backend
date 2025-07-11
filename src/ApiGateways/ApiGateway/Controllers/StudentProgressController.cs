using Business.BusinessServices.StudentProgressBusiness;
using Business.Models.StudentProgress;
using Infrastructure.Abstractions.Paging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.SeedWork;

namespace ApiGateway.Controllers
{
    [Route("api/enrollments")]
    [ApiController]
    [Authorize]
    public class StudentProgressController : ControllerBase
    {
        private readonly IStudentProgressBusiness _studentProgressBusiness;

        public StudentProgressController(IStudentProgressBusiness studentProgressBusiness)
        {
            _studentProgressBusiness = studentProgressBusiness;
        }

        [HttpPatch("{enrollmentId}/lesson-progress/{lessonId}")]
        public async Task<IActionResult> UpdateLessonProgressAsync(
            [FromRoute] int enrollmentId,
            int lessonId
        )
        {
            var result = await _studentProgressBusiness.UpdateLessonProgressAsync(
                enrollmentId,
                lessonId
            );
            return Ok(new ApiSuccessResult<StudentLessonProgressResponse>(result));
        }

        [HttpPatch("{enrollmentId}/lesson-progress/{lessonId}/section-progress/{sectionId}")]
        public async Task<IActionResult> UpdateSectionProgressAsync(
            [FromRoute] int enrollmentId,
            int lessonId,
            int sectionId
        )
        {
            var result = await _studentProgressBusiness.UpdateSectionProgressAsync(
                enrollmentId,
                lessonId,
                sectionId
            );
            return Ok(new ApiSuccessResult<StudentSectionProgressResponse>(result));
        }

        [HttpGet("{enrollmentId}/lesson-progress")]
        public async Task<IActionResult> GetPagedLessonProgressAsync([FromRoute] int enrollmentId)
        {
            var result = await _studentProgressBusiness.GetPagedLessonProgressAsycn(enrollmentId);
            return Ok(new ApiSuccessResult<PageList<StudentLessonProgressResponse>>(result));
        }

        [HttpGet("{enrollmentId}/lesson-progress/{lessonId}/section-progress")]
        public async Task<IActionResult> GetPagedSectionProgressAsync(
            [FromRoute] int enrollmentId,
            int lessonId
        )
        {
            var result = await _studentProgressBusiness.GetPagedSectionProgressAsycn(
                enrollmentId,
                lessonId
            );
            return Ok(new ApiSuccessResult<PageList<StudentSectionProgressResponse>>(result));
        }
    }
}
