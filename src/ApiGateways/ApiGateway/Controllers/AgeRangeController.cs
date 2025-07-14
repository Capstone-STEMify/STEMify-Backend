using Business.BusinessServices.AgeRangeBusiness;
using Business.Models.AgeRange;
using Infrastructure.Abstractions.Paging;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Shared.SeedWork;

namespace ApiGateway.Controllers
{
    // ⚠️ TESTING: Temporarily commented out for Classroom-only testing
    /*
    [Route("api/ageranges")]
    [ApiController]
    public class AgeRangeController : ControllerBase
    {
        private readonly IAgeRangeBusiness _ageRangeBusiness;

        public AgeRangeController(IAgeRangeBusiness ageRangeBusiness)
        {
            _ageRangeBusiness =
                ageRangeBusiness ?? throw new ArgumentNullException(nameof(ageRangeBusiness));
        }

        [EnableRateLimiting("Fixed")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAgeRangeById(int id)
        {
            var ageRange = await _ageRangeBusiness.GetAgeRangeByIdAsync(id);
            if (ageRange == null)
            {
                return NotFound($"AgeRange with ID {id} not found.");
            }
            return Ok(new ApiSuccessResult<AgeRangeResponse>(ageRange));
        }

        [HttpPost]
        public async Task<IActionResult> CreateAgeRange([FromBody] AgeRangeCreateRequest request)
        {
            if (request == null)
            {
                return BadRequest(new ApiErrorResult("Request body cannot be null."));
            }
            var ageRange = await _ageRangeBusiness.CreateAgeRangeAsync(request);

            return CreatedAtAction(
                nameof(GetAgeRangeById),
                new { id = ageRange.Id },
                new ApiSuccessResult<AgeRangeResponse>(
                    ageRange,
                    message: "Successfully create ageRange"
                )
            );
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateAgeRange(
            int id,
            [FromBody] AgeRangeUpdateRequest request
        )
        {
            if (request == null)
            {
                return BadRequest(
                    new ApiErrorResult("AgeRange ID and request body cannot be null or empty.")
                );
            }

            var updatedAgeRange = await _ageRangeBusiness.UpdateAgeRangeAsync(id, request);
            if (updatedAgeRange == null)
            {
                return NotFound($"AgeRange with ID {id} not found.");
            }

            return Ok(
                new ApiSuccessResult<AgeRangeResponse>(
                    updatedAgeRange,
                    message: "Successfully update ageRange"
                )
            );
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAgeRange(int id)
        {
            await _ageRangeBusiness.DeleteAgeRangeAsync(id);

            return Ok(new ApiSuccessResult<string?>(null, message: "Successfully delete ageRange"));
        }

        [HttpGet]
        public async Task<IActionResult> GetPagedAgeRangeList([FromQuery] AgeRangeParams request)
        {
            var ageRanges = await _ageRangeBusiness.GetPagedAgeRangeListAsync(request);

            return Ok(new ApiSuccessResult<PageList<AgeRangeResponse>>(ageRanges));
        }
    }
    */
}
