using Business.BusinessServices.SectionBusiness;
using Business.Models.Section;
using Infrastructure.Abstractions.Paging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Shared.SeedWork;

namespace ApiGateway.Controllers
{
    // ⚠️ TESTING: Temporarily commented out for Classroom-only testing
    /*
    [Route("api/sections")]
    [ApiController]
    [Authorize]
    public class SectionController : ControllerBase
    {
        private readonly ISectionBusiness _sectionBusiness;

        public SectionController(ISectionBusiness sectionBusiness)
        {
            _sectionBusiness =
                sectionBusiness ?? throw new ArgumentNullException(nameof(sectionBusiness));
        }

        [EnableRateLimiting("Fixed")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetSectionById(int id)
        {
            var section = await _sectionBusiness.GetSectionByIdAsync(id);
            if (section == null)
            {
                return NotFound($"Section with ID {id} not found.");
            }
            return Ok(new ApiSuccessResult<SectionResponse>(section));
        }

        [HttpPost]
        public async Task<IActionResult> CreateSection([FromBody] SectionCreateRequest request)
        {
            if (request == null)
            {
                return BadRequest(new ApiErrorResult("Request body cannot be null."));
            }
            var section = await _sectionBusiness.CreateSectionAsync(request);

            return CreatedAtAction(
                nameof(GetSectionById),
                new { id = section.Id },
                new ApiSuccessResult<SectionResponse>(
                    section,
                    message: "Successfully create section"
                )
            );
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateSection(
            int id,
            [FromBody] SectionUpdateRequest request
        )
        {
            if (request == null)
            {
                return BadRequest(
                    new ApiErrorResult("Section ID and request body cannot be null or empty.")
                );
            }

            var updatedSection = await _sectionBusiness.UpdateSectionAsync(id, request);
            if (updatedSection == null)
            {
                return NotFound($"Section with ID {id} not found.");
            }

            return Ok(
                new ApiSuccessResult<SectionResponse>(
                    updatedSection,
                    message: "Successfully update section"
                )
            );
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSection(int id)
        {
            await _sectionBusiness.DeleteSectionAsync(id);

            return Ok(new ApiSuccessResult<string?>(null, message: "Successfully delete section"));
        }

        [HttpGet]
        public async Task<IActionResult> GetPagedSectionList([FromQuery] SectionParams request)
        {
            var sections = await _sectionBusiness.GetPagedSectionListAsync(request);

            return Ok(new ApiSuccessResult<PageList<SectionResponse>>(sections));
        }
    }
    */
}
