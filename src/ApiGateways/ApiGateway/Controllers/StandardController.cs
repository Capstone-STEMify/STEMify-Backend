using Business.BusinessServices.StandardBusiness;
using Business.Models.Standard;
using Infrastructure.Abstractions.Paging;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Shared.SeedWork;

namespace ApiGateway.Controllers
{
    // ⚠️ TESTING: Temporarily commented out for Classroom-only testing
    /*
    [Route("api/standards")]
    [ApiController]
    public class StandardController : ControllerBase
    {
        private readonly IStandardBusiness _standardBusiness;

        public StandardController(IStandardBusiness standardBusiness)
        {
            _standardBusiness =
                standardBusiness ?? throw new ArgumentNullException(nameof(standardBusiness));
        }

        [EnableRateLimiting("Fixed")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetStandardById(int id)
        {
            var standard = await _standardBusiness.GetStandardByIdAsync(id);
            if (standard == null)
            {
                return NotFound($"Standard with ID {id} not found.");
            }
            return Ok(new ApiSuccessResult<StandardResponse>(standard));
        }

        [HttpPost]
        public async Task<IActionResult> CreateStandard([FromBody] StandardCreateRequest request)
        {
            if (request == null)
            {
                return BadRequest(new ApiErrorResult("Request body cannot be null."));
            }
            var standard = await _standardBusiness.CreateStandardAsync(request);

            return CreatedAtAction(
                nameof(GetStandardById),
                new { id = standard.Id },
                new ApiSuccessResult<StandardResponse>(
                    standard,
                    message: "Successfully create standard"
                )
            );
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateStandard(
            int id,
            [FromBody] StandardUpdateRequest request
        )
        {
            if (request == null)
            {
                return BadRequest(
                    new ApiErrorResult("Standard ID and request body cannot be null or empty.")
                );
            }

            var updatedStandard = await _standardBusiness.UpdateStandardAsync(id, request);
            if (updatedStandard == null)
            {
                return NotFound($"Standard with ID {id} not found.");
            }

            return Ok(
                new ApiSuccessResult<StandardResponse>(
                    updatedStandard,
                    message: "Successfully update standard"
                )
            );
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStandard(int id)
        {
            await _standardBusiness.DeleteStandardAsync(id);

            return Ok(new ApiSuccessResult<string?>(null, message: "Successfully delete standard"));
        }

        [HttpGet]
        public async Task<IActionResult> GetPagedStandardList([FromQuery] StandardParams request)
        {
            var standards = await _standardBusiness.GetPagedStandardListAsync(request);

            return Ok(new ApiSuccessResult<PageList<StandardResponse>>(standards));
        }
    }
    */
}
