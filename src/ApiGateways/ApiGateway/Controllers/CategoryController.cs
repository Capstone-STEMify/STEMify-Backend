using Business.BusinessServices.CategoryBusiness;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Shared.Protos.Resource;   

namespace ApiGateway.Controllers
{
    [Route("api/categories")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ILogger<CategoryController> _logger;
        private readonly ICategoryBusiness _categoryBusiness;

        public CategoryController(ILogger<CategoryController> logger, ICategoryBusiness categoryBusiness)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _categoryBusiness = categoryBusiness ?? throw new ArgumentNullException(nameof(categoryBusiness));
        }

        [EnableRateLimiting("Fixed")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategoryById(int id)
        {
            try
            {
                var category = await _categoryBusiness.GetCategoryByIdAsync(id);
                if (category == null)
                {
                    return NotFound($"Category with ID {id} not found.");
                }
                return Ok(category);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving category with ID {Id}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while retrieving the category.");
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryRequest request)
        {
            if (request == null)
            {
                return BadRequest("Request body cannot be null.");
            }
            try
            {
                var category = await _categoryBusiness.CreateCategoryAsync(request);
                return CreatedAtAction(nameof(GetCategoryById), new { id = category.Id }, category);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating category");
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while creating the category.");
            }
        }

        [HttpPut]
        public async Task<IActionResult> UpdateCategory([FromBody] UpdateCategoryRequest request)
        {
            if (request == null)
            {
                return BadRequest("Category ID and request body cannot be null or empty.");
            }
            try
            {
                var updatedCategory = await _categoryBusiness.UpdateCategoryAsync(request);
                if (updatedCategory == null)
                {
                    return NotFound($"Category with ID {request.Id} not found.");
                }
                return Ok(updatedCategory);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating category with ID {Id}", request.Id);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while updating the category.");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            try
            {
                await _categoryBusiness.DeleteCategoryAsync(id);

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting category with ID {Id}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while deleting the category.");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCategories()
        {
            try
            {
                var categories = await _categoryBusiness.GetAllCategoriesAsync();
                return Ok(categories);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all categories");
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while retrieving the categories.");
            }
        }

        [HttpGet("paged-category-list")]
        public async Task<IActionResult> GetPagedCategoryList([FromQuery] QueryCategoriesRequest request)
        {
            try
            {
                var categorys = await _categoryBusiness.GetPagedCategoryListAsync(request);
                return Ok(categorys);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching for categorys with request {@Request}", request);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while searching for categorys.");
            }
        }
    }
}
