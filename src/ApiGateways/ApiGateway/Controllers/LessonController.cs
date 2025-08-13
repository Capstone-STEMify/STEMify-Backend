using Business.BusinessServices.LessonBusiness;
using Business.BusinessServices.SectionBusiness;
using Business.Models.Lesson;
using Infrastructure.Abstractions.Paging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Shared.SeedWork;

namespace ApiGateway.Controllers
{
    [Route("api/lessons")]
    [ApiController]
    public class LessonController : ControllerBase
    {
        private readonly ILessonBusiness _lessonBusiness;
        private readonly ISectionBusiness _sectionBusiness;

        public LessonController(ILessonBusiness lessonBusiness, ISectionBusiness sectionBusiness)
        {
            _lessonBusiness =
                lessonBusiness ?? throw new ArgumentNullException(nameof(lessonBusiness));
            _sectionBusiness =
                sectionBusiness ?? throw new ArgumentNullException(nameof(sectionBusiness));
        }

        //[EnableRateLimiting("Fixed")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetLessonById(int id)
        {
            var lesson = await _lessonBusiness.GetLessonByIdAsync(id);
            if (lesson == null)
            {
                return NotFound($"Lesson with ID {id} not found.");
            }
            return Ok(new ApiSuccessResult<LessonResponse>(lesson));
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateLesson([FromForm] LessonCreateRequest request)
        {
            if (request == null)
            {
                return BadRequest(new ApiErrorResult("Request body cannot be null."));
            }
            var lesson = await _lessonBusiness.CreateLessonAsync(request);

            return CreatedAtAction(
                nameof(GetLessonById),
                new { id = lesson.Id },
                new ApiSuccessResult<LessonResponse>(lesson, message: "Successfully create lesson")
            );
        }

        [HttpPatch("{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateLesson(
            int id,
            [FromForm] LessonUpdateRequest request
        )
        {
            if (request == null)
            {
                return BadRequest(
                    new ApiErrorResult("Lesson ID and request body cannot be null or empty.")
                );
            }

            if (request.OrderedSectionIds != null && request.OrderedSectionIds.Count() > 0)
            {
                await _sectionBusiness.UpdateSectionsOrderAsync(
                    id,
                    request.OrderedSectionIds.ToList()
                );
                return Ok(
                    new ApiSuccessResult<string?>(
                        null,
                        message: "Successfully update sections order"
                    )
                );
            }
            else
            {
                var updatedLesson = await _lessonBusiness.UpdateLessonAsync(id, request);
                if (updatedLesson == null)
                {
                    return NotFound($"Lesson with ID {id} not found.");
                }
                return Ok(
                    new ApiSuccessResult<LessonResponse>(
                        updatedLesson,
                        message: "Successfully update lesson"
                    )
                );
            }
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteLesson(int id)
        {
            await _lessonBusiness.DeleteLessonAsync(id);

            return Ok(new ApiSuccessResult<string?>(null, message: "Successfully delete lesson"));
        }

        [HttpGet]
        public async Task<IActionResult> GetPagedLessonList([FromQuery] LessonParams request)
        {
            var lessons = await _lessonBusiness.GetPagedLessonListAsync(request);

            return Ok(new ApiSuccessResult<PageList<LessonResponse>>(lessons));
        }
    }
}
