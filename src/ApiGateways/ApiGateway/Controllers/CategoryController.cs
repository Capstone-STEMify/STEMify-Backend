using Business.BusinessServices.CategoryBusiness;
using Business.Models.Category;
using Infrastructure.Abstractions.Paging;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Shared.SeedWork;

namespace ApiGateway.Controllers
{
    // ⚠️ TESTING: Temporarily commented out for Classroom-only testing
    /*
    [Route("api/categories")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryBusiness _courseBusiness;

        public CategoryController(ICategoryBusiness courseBusiness)
        {
            _courseBusiness =
                courseBusiness ?? throw new ArgumentNullException(nameof(courseBusiness));
        }

        [EnableRateLimiting("Fixed")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategoryById(int id)
        {
            var course = await _courseBusiness.GetCategoryByIdAsync(id);
            if (course == null)
            {
                return NotFound($"Category with ID {id} not found.");
            }
            return Ok(new ApiSuccessResult<CategoryResponse>(course));
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory([FromBody] CategoryCreateRequest request)
        {
            if (request == null)
            {
                return BadRequest(new ApiErrorResult("Request body cannot be null."));
            }
            var course = await _courseBusiness.CreateCategoryAsync(request);

            return CreatedAtAction(
                nameof(GetCategoryById),
                new { id = course.Id },
                new ApiSuccessResult<CategoryResponse>(
                    course,
                    message: "Successfully create course"
                )
            );
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateCategory(
            int id,
            [FromBody] CategoryUpdateRequest request
        )
        {
            if (request == null)
            {
                return BadRequest(
                    new ApiErrorResult("Category ID and request body cannot be null or empty.")
                );
            }

            var updatedCategory = await _courseBusiness.UpdateCategoryAsync(id, request);
            if (updatedCategory == null)
            {
                return NotFound($"Category with ID {id} not found.");
            }

            return Ok(
                new ApiSuccessResult<CategoryResponse>(
                    updatedCategory,
                    message: "Successfully update course"
                )
            );
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            await _courseBusiness.DeleteCategoryAsync(id);

            return Ok(new ApiSuccessResult<string?>(null, message: "Successfully delete course"));
        }

        [HttpGet]
        public async Task<IActionResult> GetPagedCategoryList([FromQuery] CategoryParams request)
        {
            var categories = await _courseBusiness.GetPagedCategoryListAsync(request);

            return Ok(new ApiSuccessResult<PageList<CategoryResponse>>(categories));
        }
    }
    */
}
