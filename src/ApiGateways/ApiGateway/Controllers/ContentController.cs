using Business.BusinessServices.ContentBusiness;
using Business.Models.Content;
using Infrastructure.Abstractions.Paging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Shared.SeedWork;

namespace ApiGateway.Controllers
{
    // ⚠️ TESTING: Temporarily commented out for Classroom-only testing
    /*
    [Route("api/contents")]
    [ApiController]
    [Authorize]
    public class ContentController : ControllerBase
    {
        private readonly IContentBusiness _contentBusiness;

        public ContentController(IContentBusiness contentBusiness)
        {
            _contentBusiness =
                contentBusiness ?? throw new ArgumentNullException(nameof(contentBusiness));
        }

        [EnableRateLimiting("Fixed")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetContentById(int id)
        {
            var content = await _contentBusiness.GetContentByIdAsync(id);
            if (content == null)
            {
                return NotFound($"Content with ID {id} not found.");
            }
            return Ok(new ApiSuccessResult<ContentResponse>(content));
        }

        [HttpPost]
        public async Task<IActionResult> CreateContent([FromForm] ContentCreateRequest request)
        {
            if (request == null)
            {
                return BadRequest(new ApiErrorResult("Request body cannot be null."));
            }
            var content = await _contentBusiness.CreateContentAsync(request);

            return CreatedAtAction(
                nameof(GetContentById),
                new { id = content.Id },
                new ApiSuccessResult<ContentResponse>(
                    content,
                    message: "Successfully create content"
                )
            );
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateContent(
            int id,
            [FromForm] ContentUpdateRequest request
        )
        {
            if (request == null)
            {
                return BadRequest(
                    new ApiErrorResult("Content ID and request body cannot be null or empty.")
                );
            }

            var updatedContent = await _contentBusiness.UpdateContentAsync(id, request);
            if (updatedContent == null)
            {
                return NotFound($"Content with ID {id} not found.");
            }

            return Ok(
                new ApiSuccessResult<ContentResponse>(
                    updatedContent,
                    message: "Successfully update content"
                )
            );
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteContent(int id)
        {
            await _contentBusiness.DeleteContentAsync(id);

            return Ok(new ApiSuccessResult<string?>(null, message: "Successfully delete content"));
        }

        [HttpGet]
        public async Task<IActionResult> GetPagedContentList([FromQuery] ContentParams request)
        {
            var contents = await _contentBusiness.GetPagedContentListAsync(request);

            return Ok(new ApiSuccessResult<PageList<ContentResponse>>(contents));
        }
    }
    */
}
