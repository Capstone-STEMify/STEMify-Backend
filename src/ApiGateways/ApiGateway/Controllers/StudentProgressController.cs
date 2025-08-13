using Business.BusinessServices.StudentProgressBusiness;
using Business.Models.StudentProgress;
using Infrastructure.Abstractions.Paging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.SeedWork;

namespace ApiGateway.Controllers
{
    [Route("api/student-progress")]
    [ApiController]
    [Authorize]
    public class StudentProgressController : ControllerBase
    {
        private readonly IStudentProgressBusiness _studentProgressBusiness;

        public StudentProgressController(IStudentProgressBusiness studentProgressBusiness)
        {
            _studentProgressBusiness = studentProgressBusiness;
        }

        [HttpPatch("{enrollmentId}")]
        public async Task<IActionResult> UpdateStudentProgressAsync(
            int enrollmentId,
            [FromBody] UpdateStudentProgressRequest request
        )
        {
            if (request.SectionId.HasValue)
            {
                var sectionResult = await _studentProgressBusiness.UpdateSectionProgressAsync(
                    enrollmentId,
                    request.LessonId,
                    request.SectionId.Value
                );

                return Ok(new ApiSuccessResult<StudentSectionProgressResponse>(sectionResult));
            }
            else
            {
                var lessonResult = await _studentProgressBusiness.UpdateLessonProgressAsync(
                    enrollmentId,
                    request.LessonId
                );

                return Ok(new ApiSuccessResult<StudentLessonProgressResponse>(lessonResult));
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetStudentProgressAsync(
            [FromQuery] int enrollmentId,
            [FromQuery] int? lessonId = null
        )
        {
            if (lessonId.HasValue)
            {
                var sectionProgress = await _studentProgressBusiness.GetPagedSectionProgressAsycn(
                    enrollmentId,
                    lessonId.Value
                );
                return Ok(
                    new ApiSuccessResult<PageList<StudentSectionProgressResponse>>(sectionProgress)
                );
            }
            else
            {
                var lessonProgress = await _studentProgressBusiness.GetPagedLessonProgressAsycn(
                    enrollmentId
                );
                return Ok(
                    new ApiSuccessResult<PageList<StudentLessonProgressResponse>>(lessonProgress)
                );
            }
        }
    }
}
