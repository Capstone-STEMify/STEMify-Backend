using Business.BusinessServices.CourseBusiness;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Shared.Protos.Resource;   

namespace ApiGateway.Controllers
{
    [Route("api/courses")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly ILogger<CourseController> _logger;
        private readonly ICourseBusiness _courseBusiness;

        public CourseController(ILogger<CourseController> logger, ICourseBusiness courseBusiness)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _courseBusiness = courseBusiness ?? throw new ArgumentNullException(nameof(courseBusiness));
        }

        [EnableRateLimiting("Fixed")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCourseById(int id)
        {
            try
            {
                var course = await _courseBusiness.GetCourseByIdAsync(id);
                if (course == null)
                {
                    return NotFound($"Course with ID {id} not found.");
                }
                return Ok(course);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving course with ID {Id}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while retrieving the course.");
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateCourse([FromBody] CreateCourseRequest request)
        {
            if (request == null)
            {
                return BadRequest("Request body cannot be null.");
            }
            try
            {
                var course = await _courseBusiness.CreateCourseAsync(request);
                return CreatedAtAction(nameof(GetCourseById), new { id = course.Id }, course);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating course");
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while creating the course.");
            }
        }

        [HttpPut]
        public async Task<IActionResult> UpdateCourse([FromBody] UpdateCourseRequest request)
        {
            if (request == null)
            {
                return BadRequest("Course ID and request body cannot be null or empty.");
            }
            try
            {
                var updatedCourse = await _courseBusiness.UpdateCourseAsync(request);
                if (updatedCourse == null)
                {
                    return NotFound($"Course with ID {request.Id} not found.");
                }
                return Ok(updatedCourse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating course with ID {Id}", request.Id);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while updating the course.");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            try
            {
                await _courseBusiness.DeleteCourseAsync(id);

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting course with ID {Id}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while deleting the course.");
            }
        }

        [HttpGet("course-list")]
        public async Task<IActionResult> GetAllCourses()
        {
            try
            {
                var courses = await _courseBusiness.GetAllCoursesAsync();
                return Ok(courses);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all courses");
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while retrieving the courses.");
            }
        }

        [HttpGet("paged-course-list")]
        public async Task<IActionResult> GetPagedCourseList([FromQuery] QueryCoursesRequest request)
        {
            try
            {
                var courses = await _courseBusiness.GetPagedCourseList(request);
                return Ok(courses);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching for courses with request {@Request}", request);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while searching for courses.");
            }
        }
    }
}
