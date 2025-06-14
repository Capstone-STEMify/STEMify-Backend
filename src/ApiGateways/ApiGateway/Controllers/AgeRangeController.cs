using Business.BusinessServices.AgeRangeBusiness;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Shared.Protos.Resource;

namespace ApiGateway.Controllers
{
    [Route("api/ageRanges")]
    [ApiController]
    public class AgeRangeController : ControllerBase
    {
        private readonly ILogger<AgeRangeController> _logger;
        private readonly IAgeRangeBusiness _ageRangeBusiness;

        public AgeRangeController(ILogger<AgeRangeController> logger, IAgeRangeBusiness ageRangeBusiness)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _ageRangeBusiness = ageRangeBusiness ?? throw new ArgumentNullException(nameof(ageRangeBusiness));
        }

        [EnableRateLimiting("Fixed")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAgeRangeById(int id)
        {
            try
            {
                var ageRange = await _ageRangeBusiness.GetAgeRangeByIdAsync(id);
                if (ageRange == null)
                {
                    return NotFound($"AgeRange with ID {id} not found.");
                }
                return Ok(ageRange);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving ageRange with ID {Id}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while retrieving the ageRange.");
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateAgeRange([FromBody] CreateAgeRangeRequest request)
        {
            if (request == null)
            {
                return BadRequest("Request body cannot be null.");
            }
            try
            {
                var ageRange = await _ageRangeBusiness.CreateAgeRangeAsync(request);
                return CreatedAtAction(nameof(GetAgeRangeById), new { id = ageRange.Id }, ageRange);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating ageRange");
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while creating the ageRange.");
            }
        }

        [HttpPut]
        public async Task<IActionResult> UpdateAgeRange([FromBody] UpdateAgeRangeRequest request)
        {
            if (request == null)
            {
                return BadRequest("AgeRange ID and request body cannot be null or empty.");
            }
            try
            {
                var updatedAgeRange = await _ageRangeBusiness.UpdateAgeRangeAsync(request);
                if (updatedAgeRange == null)
                {
                    return NotFound($"AgeRange with ID {request.Id} not found.");
                }
                return Ok(updatedAgeRange);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating ageRange with ID {Id}", request.Id);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while updating the ageRange.");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAgeRange(int id)
        {
            try
            {
                await _ageRangeBusiness.DeleteAgeRangeAsync(id);

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting ageRange with ID {Id}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while deleting the ageRange.");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAgeRanges()
        {
            try
            {
                var ageRanges = await _ageRangeBusiness.GetAllAgeRangesAsync();
                return Ok(ageRanges);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all ageRanges");
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while retrieving the ageRanges.");
            }
        }

        [HttpGet("paged-age-range-list")]
        public async Task<IActionResult> GetPagedAgeRangeListAsync([FromQuery] QueryAgeRangesRequest query)
        {
            try
            {
                var ageRanges = await _ageRangeBusiness.GetPagedAgeRangeListAsync(query);
                return Ok(ageRanges);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching ageRanges with query {Query}", query);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while searching for ageRanges.");
            }
        }
    }
}
