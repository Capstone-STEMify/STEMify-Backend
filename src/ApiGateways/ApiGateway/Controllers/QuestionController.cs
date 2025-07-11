using Business.BusinessServices.QuestionBusiness;
using Business.Models.Question;
using Infrastructure.Abstractions.Paging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Shared.SeedWork;

namespace ApiGateway.Controllers
{
    // ⚠️ TESTING: Temporarily commented out for Classroom-only testing
    /*
    [Route("api/questions")]
    [ApiController]
    [Authorize]
    public class QuestionController : ControllerBase
    {
        private readonly IQuestionBusiness _questionBusiness;

        public QuestionController(IQuestionBusiness questionBusiness)
        {
            _questionBusiness =
                questionBusiness ?? throw new ArgumentNullException(nameof(questionBusiness));
        }

        [EnableRateLimiting("Fixed")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetQuestionById(int id)
        {
            var question = await _questionBusiness.GetQuestionByIdAsync(id);
            if (question == null)
            {
                return NotFound($"Question with ID {id} not found.");
            }
            return Ok(new ApiSuccessResult<QuestionResponse>(question));
        }

        [HttpPost]
        public async Task<IActionResult> CreateQuestion([FromBody] QuestionCreateRequest request)
        {
            if (request == null)
            {
                return BadRequest(new ApiErrorResult("Request body cannot be null."));
            }
            var question = await _questionBusiness.CreateQuestionAsync(request);

            return CreatedAtAction(
                nameof(GetQuestionById),
                new { id = question.Id },
                new ApiSuccessResult<QuestionResponse>(
                    question,
                    message: "Successfully create question"
                )
            );
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateQuestion(
            int id,
            [FromBody] QuestionUpdateRequest request
        )
        {
            if (request == null)
            {
                return BadRequest(
                    new ApiErrorResult("Question ID and request body cannot be null or empty.")
                );
            }

            var updatedQuestion = await _questionBusiness.UpdateQuestionAsync(id, request);
            if (updatedQuestion == null)
            {
                return NotFound($"Question with ID {id} not found.");
            }

            return Ok(
                new ApiSuccessResult<QuestionResponse>(
                    updatedQuestion,
                    message: "Successfully update question"
                )
            );
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteQuestion(int id)
        {
            await _questionBusiness.DeleteQuestionAsync(id);

            return Ok(new ApiSuccessResult<string?>(null, message: "Successfully delete question"));
        }

        [HttpGet]
        public async Task<IActionResult> GetPagedQuestionList([FromQuery] QuestionParams request)
        {
            var questions = await _questionBusiness.GetPagedQuestionListAsync(request);

            return Ok(new ApiSuccessResult<PageList<QuestionResponse>>(questions));
        }
    }
    */
}
