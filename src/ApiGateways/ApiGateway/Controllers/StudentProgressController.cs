using Business.BusinessServices.StudentProgressBusiness;
using Business.Models.StudentProgress;
using Microsoft.AspNetCore.Mvc;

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
        [HttpPost("{enrollmentId}/lessons")]
        public async Task<IActionResult> CreateLessonProgressAsync(
            [FromRoute] int enrollmentId,
            [FromBody] StudentLessonProgressCreateRequest request
        )
        {
            request.EnrollmentId = enrollmentId;
            var result = await _studentProgressBusiness.CreateLessonProgressAsync(request);
            return Ok(result);
        }
        [HttpPost("lessons/{lessonProgressId}/sections")]
        public async Task<IActionResult> CreateSectionProgressAsync(
            [FromRoute] int lessonProgressId,
            [FromBody] StudentSectionProgressCreateRequest request
        )
        {
            request.LessonProgressId = lessonProgressId;
            var result = await _studentProgressBusiness.CreateSectionProgressAsync(request);
            return Ok(result);
        }
        [HttpGet("{enrollmentId}/lessons")]
        public async Task<IActionResult> GetPagedLessonProgressAsync([FromRoute] int enrollmentId)
        {
            var result = await _studentProgressBusiness.GetPagedLessonProgressAsycn(enrollmentId);
            return Ok(result);
        }
        [HttpGet("lessons/{lessonProgressId}/sections")]
        public async Task<IActionResult> GetPagedSectionProgressAsync([FromRoute] int lessonProgressId)
        {
            var result = await _studentProgressBusiness.GetPagedSectionProgressAsycn(lessonProgressId);
            return Ok(result);
        }
    }
}
