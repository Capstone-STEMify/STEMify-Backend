using Business.BusinessServices.StudentProgressBusiness;
using Business.Models.StudentProgress;
using Infrastructure.Abstractions.Paging;
using Microsoft.AspNetCore.Mvc;
using Shared.SeedWork;

namespace ApiGateway.Controllers
{
    [Route("api/student-progress")]
    [ApiController]
    public class StudentProgressController : ControllerBase
    {
        private readonly IStudentProgressBusiness _studentProgressBusiness;
        public StudentProgressController(IStudentProgressBusiness studentProgressBusiness)
        {
            _studentProgressBusiness = studentProgressBusiness;
        }
        [HttpPatch("{enrollmentId}/lessons/{lessonId}")]
        public async Task<IActionResult> CreateLessonProgressAsync(
            [FromRoute] int enrollmentId, int lessonId
        )
        {
            var result = await _studentProgressBusiness.CreateLessonProgressAsync(enrollmentId, lessonId);
            return Ok(new ApiSuccessResult<StudentLessonProgressResponse>(result));
        }
        [HttpPatch("lessons/{lessonProgressId}/sections/{sectionId}")]
        public async Task<IActionResult> CreateSectionProgressAsync(
            [FromRoute] int lessonProgressId, int sectionId
        )
        {
            var result = await _studentProgressBusiness.CreateSectionProgressAsync(lessonProgressId, sectionId);
            return Ok(new ApiSuccessResult<StudentSectionProgressResponse>(result));
        }
        [HttpGet("{enrollmentId}/lessons")]
        public async Task<IActionResult> GetPagedLessonProgressAsync([FromRoute] int enrollmentId)
        {
            var result = await _studentProgressBusiness.GetPagedLessonProgressAsycn(enrollmentId);
            return Ok(new ApiSuccessResult<PageList<StudentLessonProgressResponse>>(result));
        }
        [HttpGet("lessons/{lessonProgressId}/sections")]
        public async Task<IActionResult> GetPagedSectionProgressAsync([FromRoute] int lessonProgressId)
        {
            var result = await _studentProgressBusiness.GetPagedSectionProgressAsycn(lessonProgressId);
            return Ok(new ApiSuccessResult<PageList<StudentSectionProgressResponse>>(result));
        }
    }
}
