using Business.BusinessServices.CourseBusiness;
using Business.BusinessServices.LessonBusiness;
using Business.Models.Course;
using Infrastructure.Abstractions.Paging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Shared.SeedWork;

namespace ApiGateway.Controllers
{
    [Route("api/courses")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly ICourseBusiness _courseBusiness;
        private readonly ILessonBusiness _lessonBusiness;

        public CourseController(ICourseBusiness courseBusiness, ILessonBusiness lessonBusiness)
        {
            _courseBusiness =
                courseBusiness ?? throw new ArgumentNullException(nameof(courseBusiness));
            _lessonBusiness =
                lessonBusiness ?? throw new ArgumentNullException(nameof(lessonBusiness));
        }

        //[EnableRateLimiting("Fixed")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCourseById(int id)
        {
            var course = await _courseBusiness.GetCourseByIdAsync(id);
            if (course == null)
            {
                return NotFound($"Course with ID {id} not found.");
            }
            return Ok(new ApiSuccessResult<CourseResponse>(course));
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateCourse([FromForm] CourseCreateRequest request)
        {
            if (request == null)
            {
                return BadRequest(new ApiErrorResult("Request body cannot be null."));
            }
            var course = await _courseBusiness.CreateCourseAsync(request);

            return CreatedAtAction(
                nameof(GetCourseById),
                new { id = course.Id },
                new ApiSuccessResult<CourseResponse>(course, message: "Successfully create course")
            );
        }

        [HttpPatch("{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateCourse(
            int id,
            [FromForm] CourseUpdateRequest request
        )
        {
            if (request == null)
            {
                return BadRequest(
                    new ApiErrorResult("Course ID and request body cannot be null or empty.")
                );
            }

            if (request.OrderedLessonIds != null && request.OrderedLessonIds.Count > 0)
            {
                await _lessonBusiness.UpdateLessonsOrderAsync(id, request.OrderedLessonIds);
                return Ok(
                    new ApiSuccessResult<string?>(
                        null,
                        message: "Successfully update lessons order"
                    )
                );
            }
            else
            {
                var updatedCourse = await _courseBusiness.UpdateCourseAsync(id, request);
                if (updatedCourse == null)
                {
                    return NotFound($"Course with ID {id} not found.");
                }

                return Ok(
                    new ApiSuccessResult<CourseResponse>(
                        updatedCourse,
                        message: "Successfully update course"
                    )
                );
            }
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            await _courseBusiness.DeleteCourseAsync(id);

            return Ok(new ApiSuccessResult<string?>(null, message: "Successfully delete course"));
        }

        [HttpGet]
        public async Task<IActionResult> GetPagedCourseList([FromQuery] CourseParams request)
        {
            var courses = await _courseBusiness.GetPagedCourseListAsync(request);

            return Ok(new ApiSuccessResult<PageList<CourseResponse>>(courses));
        }
    }
}
