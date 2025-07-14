using Business.BusinessServices.AnswerBusiness;
using Business.Models.Answer;
using Infrastructure.Abstractions.Paging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Shared.SeedWork;

namespace ApiGateway.Controllers
{
    // ⚠️ TESTING: Temporarily commented out for Classroom-only testing
    /*
    [Route("api/answers")]
    [ApiController]
    [Authorize]
    public class AnswerController : ControllerBase
    {
        private readonly IAnswerBusiness _answerBusiness;

        public AnswerController(IAnswerBusiness answerBusiness)
        {
            _answerBusiness =
                answerBusiness ?? throw new ArgumentNullException(nameof(answerBusiness));
        }

        [EnableRateLimiting("Fixed")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAnswerById(int id)
        {
            var answer = await _answerBusiness.GetAnswerByIdAsync(id);
            if (answer == null)
            {
                return NotFound($"Answer with ID {id} not found.");
            }
            return Ok(new ApiSuccessResult<AnswerResponse>(answer));
        }

        [HttpPost]
        public async Task<IActionResult> CreateAnswer([FromBody] AnswerCreateRequest request)
        {
            if (request == null)
            {
                return BadRequest(new ApiErrorResult("Request body cannot be null."));
            }
            var answer = await _answerBusiness.CreateAnswerAsync(request);

            return CreatedAtAction(
                nameof(GetAnswerById),
                new { id = answer.Id },
                new ApiSuccessResult<AnswerResponse>(answer, message: "Successfully create answer")
            );
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateAnswer(
            int id,
            [FromBody] AnswerUpdateRequest request
        )
        {
            if (request == null)
            {
                return BadRequest(
                    new ApiErrorResult("Answer ID and request body cannot be null or empty.")
                );
            }

            var updatedAnswer = await _answerBusiness.UpdateAnswerAsync(id, request);
            if (updatedAnswer == null)
            {
                return NotFound($"Answer with ID {id} not found.");
            }

            return Ok(
                new ApiSuccessResult<AnswerResponse>(
                    updatedAnswer,
                    message: "Successfully update answer"
                )
            );
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAnswer(int id)
        {
            await _answerBusiness.DeleteAnswerAsync(id);

            return Ok(new ApiSuccessResult<string?>(null, message: "Successfully delete answer"));
        }

        [HttpGet]
        public async Task<IActionResult> GetPagedAnswerList([FromQuery] AnswerParams request)
        {
            var answers = await _answerBusiness.GetPagedAnswerListAsync(request);

            return Ok(new ApiSuccessResult<PageList<AnswerResponse>>(answers));
        }
    }
    */
}
