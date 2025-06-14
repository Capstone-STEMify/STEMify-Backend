using Business.BusinessServices.StandardBusiness;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Shared.Protos.Resource;

namespace ApiGateway.Controllers
{
    [Route("api/standards")]
    [ApiController]
    public class StandardController : ControllerBase
    {
        private readonly ILogger<StandardController> _logger;
        private readonly IStandardBusiness _standardBusiness;

        public StandardController(ILogger<StandardController> logger, IStandardBusiness standardBusiness)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _standardBusiness = standardBusiness ?? throw new ArgumentNullException(nameof(standardBusiness));
        }

        [EnableRateLimiting("Fixed")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetStandardById(int id)
        {
            try
            {
                var standard = await _standardBusiness.GetStandardByIdAsync(id);
                if (standard == null)
                {
                    return NotFound($"Standard with ID {id} not found.");
                }
                return Ok(standard);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving standard with ID {Id}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while retrieving the standard.");
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateStandard([FromBody] CreateStandardRequest request)
        {
            if (request == null)
            {
                return BadRequest("Request body cannot be null.");
            }
            try
            {
                var standard = await _standardBusiness.CreateStandardAsync(request);
                return CreatedAtAction(nameof(GetStandardById), new { id = standard.Id }, standard);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating standard");
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while creating the standard.");
            }
        }

        [HttpPut]
        public async Task<IActionResult> UpdateStandard([FromBody] UpdateStandardRequest request)
        {
            if (request == null)
            {
                return BadRequest("Standard ID and request body cannot be null or empty.");
            }
            try
            {
                var updatedStandard = await _standardBusiness.UpdateStandardAsync(request);
                if (updatedStandard == null)
                {
                    return NotFound($"Standard with ID {request.Id} not found.");
                }
                return Ok(updatedStandard);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating standard with ID {Id}", request.Id);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while updating the standard.");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStandard(int id)
        {
            try
            {
                await _standardBusiness.DeleteStandardAsync(id);

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting standard with ID {Id}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while deleting the standard.");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllStandards()
        {
            try
            {
                var standards = await _standardBusiness.GetAllStandardsAsync();
                return Ok(standards);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all standards");
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while retrieving the standards.");
            }
        }

        [HttpGet("paged-standard-list")]
        public async Task<IActionResult> GetPagedStandardList([FromQuery] QueryStandardsRequest request)
        {
            try
            {
                var standards = await _standardBusiness.GetPagedStandardListAsync(request);
                return Ok(standards);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching for standards with request {@Request}", request);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while searching for standards.");
            }
        }
    }
}
