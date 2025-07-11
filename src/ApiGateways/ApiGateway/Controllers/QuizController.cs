using Business.BusinessServices.QuizBusiness;
using Business.Models.Quiz;
using Infrastructure.Abstractions.Paging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Shared.SeedWork;

namespace ApiGateway.Controllers
{
    // ⚠️ TESTING: Temporarily commented out for Classroom-only testing
    /*
    [Route("api/quizzes")]
    [ApiController]
    [Authorize]
    public class QuizController : ControllerBase
    {
        private readonly IQuizBusiness _quizBusiness;

        public QuizController(IQuizBusiness quizBusiness)
        {
            _quizBusiness = quizBusiness ?? throw new ArgumentNullException(nameof(quizBusiness));
        }

        [EnableRateLimiting("Fixed")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetQuizById(int id)
        {
            var quiz = await _quizBusiness.GetQuizByIdAsync(id);
            if (quiz == null)
            {
                return NotFound($"Quiz with ID {id} not found.");
            }
            return Ok(new ApiSuccessResult<QuizResponse>(quiz));
        }

        [HttpPost]
        public async Task<IActionResult> CreateQuiz([FromBody] QuizCreateRequest request)
        {
            if (request == null)
            {
                return BadRequest(new ApiErrorResult("Request body cannot be null."));
            }
            var quiz = await _quizBusiness.CreateQuizAsync(request);

            return CreatedAtAction(
                nameof(GetQuizById),
                new { id = quiz.Id },
                new ApiSuccessResult<QuizResponse>(quiz, message: "Successfully create quiz")
            );
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateQuiz(int id, [FromBody] QuizUpdateRequest request)
        {
            if (request == null)
            {
                return BadRequest(
                    new ApiErrorResult("Quiz ID and request body cannot be null or empty.")
                );
            }

            var updatedQuiz = await _quizBusiness.UpdateQuizAsync(id, request);
            if (updatedQuiz == null)
            {
                return NotFound($"Quiz with ID {id} not found.");
            }

            return Ok(
                new ApiSuccessResult<QuizResponse>(updatedQuiz, message: "Successfully update quiz")
            );
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteQuiz(int id)
        {
            await _quizBusiness.DeleteQuizAsync(id);

            return Ok(new ApiSuccessResult<string?>(null, message: "Successfully delete quiz"));
        }

        [HttpGet]
        public async Task<IActionResult> GetPagedQuizList([FromQuery] QuizParams request)
        {
            var quizzes = await _quizBusiness.GetPagedQuizListAsync(request);

            return Ok(new ApiSuccessResult<PageList<QuizResponse>>(quizzes));
        }
    }
    */
}
