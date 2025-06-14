using Business.BusinessServices.SkillBusiness;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Shared.Protos.Resource;

namespace ApiGateway.Controllers
{
    [Route("api/skills")]
    [ApiController]
    public class SkillController : ControllerBase
    {
        private readonly ILogger<SkillController> _logger;
        private readonly ISkillBusiness _skillBusiness;

        public SkillController(ILogger<SkillController> logger, ISkillBusiness skillBusiness)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _skillBusiness = skillBusiness ?? throw new ArgumentNullException(nameof(skillBusiness));
        }

        [EnableRateLimiting("Fixed")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetSkillById(int id)
        {
            try
            {
                var skill = await _skillBusiness.GetSkillByIdAsync(id);
                if (skill == null)
                {
                    return NotFound($"Skill with ID {id} not found.");
                }
                return Ok(skill);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving skill with ID {Id}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while retrieving the skill.");
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateSkill([FromBody] CreateSkillRequest request)
        {
            if (request == null)
            {
                return BadRequest("Request body cannot be null.");
            }
            try
            {
                var skill = await _skillBusiness.CreateSkillAsync(request);
                return CreatedAtAction(nameof(GetSkillById), new { id = skill.Id }, skill);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating skill");
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while creating the skill.");
            }
        }

        [HttpPut]
        public async Task<IActionResult> UpdateSkill([FromBody] UpdateSkillRequest request)
        {
            if (request == null)
            {
                return BadRequest("Skill ID and request body cannot be null or empty.");
            }
            try
            {
                var updatedSkill = await _skillBusiness.UpdateSkillAsync(request);
                if (updatedSkill == null)
                {
                    return NotFound($"Skill with ID {request.Id} not found.");
                }
                return Ok(updatedSkill);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating skill with ID {Id}", request.Id);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while updating the skill.");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSkill(int id)
        {
            try
            {
                await _skillBusiness.DeleteSkillAsync(id);

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting skill with ID {Id}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while deleting the skill.");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllSkills()
        {
            try
            {
                var skills = await _skillBusiness.GetAllSkillsAsync();
                return Ok(skills);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all skills");
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while retrieving the skills.");
            }
        }

        [HttpGet("paged-skill-list")]
        public async Task<IActionResult> GetPagedSkillList([FromQuery] QuerySkillsRequest request)
        {
            try
            {
                var skills = await _skillBusiness.GetPagedSkillListAsync(request);
                return Ok(skills);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching for skills with request {@Request}", request);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while searching for skills.");
            }
        }
    }
}
