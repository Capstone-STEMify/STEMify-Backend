using Identity.Application.Users.Commands.CreateStudentProfile;
using Identity.Application.Users.Commands.UpdateStudentProfile;
using Identity.Application.Users.Queries.GetAllStudents;
using Identity.Application.Users.Queries.GetStudentProfile;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.SeedWork;

namespace Identity.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
//[Authorize]
public class StudentController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<StudentController> _logger;

    public StudentController(IMediator mediator, ILogger<StudentController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Create student profile for current user
    /// </summary>
    [HttpPost("profile")]
    public async Task<IActionResult> CreateProfile([FromBody] CreateStudentProfileCommand command)
    {
        try
        {
            var result = await _mediator.Send(command);
            return Ok(ApiResult<Guid>.Succeeded(result));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating student profile");
            return BadRequest(ApiResult<string>.Failed(ex.Message));
        }
    }

    /// <summary>
    /// Update student profile for current user
    /// </summary>
    [HttpPut("profile")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateStudentProfileCommand command)
    {
        try
        {
            await _mediator.Send(command);
            return Ok(ApiResult<string>.Succeeded("Profile updated successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating student profile");
            return BadRequest(ApiResult<string>.Failed(ex.Message));
        }
    }

    /// <summary>
    /// Get student profile by user ID
    /// </summary>
    [HttpGet("profile/{userId:guid}")]
    public async Task<IActionResult> GetProfile(Guid userId)
    {
        try
        {
            var query = new GetStudentProfileQuery { UserId = userId };
            var result = await _mediator.Send(query);
            return Ok(ApiResult<GetStudentProfileResponse>.Succeeded(result));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting student profile for user {UserId}", userId);
            return BadRequest(ApiResult<string>.Failed(ex.Message));
        }
    }

    /// <summary>
    /// Get current user's student profile
    /// </summary>
    [HttpGet("profile/me")]
    public async Task<IActionResult> GetMyProfile()
    {
        try
        {
            var query = new GetMyStudentProfileQuery();
            var result = await _mediator.Send(query);
            return Ok(ApiResult<GetStudentProfileResponse>.Succeeded(result));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting current user's student profile");
            return BadRequest(ApiResult<string>.Failed(ex.Message));
        }
    }

    /// <summary>
    /// Get all students with pagination
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAllStudents([FromQuery] GetAllStudentsQuery query)
    {
        try
        {
            var result = await _mediator.Send(query);
            return Ok(ApiResult<GetAllStudentsResponse>.Succeeded(result));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all students");
            return BadRequest(ApiResult<string>.Failed(ex.Message));
        }
    }

    /// <summary>
    /// Search students by major
    /// </summary>
    [HttpGet("search")]
    public async Task<IActionResult> SearchStudents([FromQuery] SearchStudentsQuery query)
    {
        try
        {
            var result = await _mediator.Send(query);
            return Ok(ApiResult<GetAllStudentsResponse>.Succeeded(result));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching students");
            return BadRequest(ApiResult<string>.Failed(ex.Message));
        }
    }

    /// <summary>
    /// Get students by age range
    /// </summary>
    [HttpGet("age-range")]
    public async Task<IActionResult> GetStudentsByAgeRange(
        [FromQuery] GetStudentsByAgeRangeQuery query
    )
    {
        try
        {
            var result = await _mediator.Send(query);
            return Ok(ApiResult<GetAllStudentsResponse>.Succeeded(result));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting students by age range");
            return BadRequest(ApiResult<string>.Failed(ex.Message));
        }
    }
}
