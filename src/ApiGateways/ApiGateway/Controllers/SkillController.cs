using Business.BusinessServices.SkillBusiness;
using Business.Models.Skill;
using Infrastructure.Abstractions.Paging;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Shared.SeedWork;

namespace ApiGateway.Controllers
{
    // ⚠️ TESTING: Temporarily commented out for Classroom-only testing
    /*
    [Route("api/skills")]
    [ApiController]
    public class SkillController : ControllerBase
    {
        private readonly ISkillBusiness _skillBusiness;

        public SkillController(ISkillBusiness skillBusiness)
        {
            _skillBusiness =
                skillBusiness ?? throw new ArgumentNullException(nameof(skillBusiness));
        }

        [EnableRateLimiting("Fixed")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetSkillById(int id)
        {
            var skill = await _skillBusiness.GetSkillByIdAsync(id);
            if (skill == null)
            {
                return NotFound($"Skill with ID {id} not found.");
            }
            return Ok(new ApiSuccessResult<SkillResponse>(skill));
        }

        [HttpPost]
        public async Task<IActionResult> CreateSkill([FromBody] SkillCreateRequest request)
        {
            if (request == null)
            {
                return BadRequest(new ApiErrorResult("Request body cannot be null."));
            }
            var skill = await _skillBusiness.CreateSkillAsync(request);

            return CreatedAtAction(
                nameof(GetSkillById),
                new { id = skill.Id },
                new ApiSuccessResult<SkillResponse>(skill, message: "Successfully create skill")
            );
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateSkill(int id, [FromBody] SkillUpdateRequest request)
        {
            if (request == null)
            {
                return BadRequest(
                    new ApiErrorResult("Skill ID and request body cannot be null or empty.")
                );
            }

            var updatedSkill = await _skillBusiness.UpdateSkillAsync(id, request);
            if (updatedSkill == null)
            {
                return NotFound($"Skill with ID {id} not found.");
            }

            return Ok(
                new ApiSuccessResult<SkillResponse>(
                    updatedSkill,
                    message: "Successfully update skill"
                )
            );
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSkill(int id)
        {
            await _skillBusiness.DeleteSkillAsync(id);

            return Ok(new ApiSuccessResult<string?>(null, message: "Successfully delete skill"));
        }

        [HttpGet]
        public async Task<IActionResult> GetPagedSkillList([FromQuery] SkillParams request)
        {
            var skills = await _skillBusiness.GetPagedSkillListAsync(request);

            return Ok(new ApiSuccessResult<PageList<SkillResponse>>(skills));
        }
    }
    */
}
