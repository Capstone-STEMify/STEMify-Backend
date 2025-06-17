using Identity.Application.Users.Commands.CreateTeacherProfile;
using Identity.Application.Users.Commands.UpdateTeacherProfile;
using Identity.Application.Users.Queries.GetAllTeachers;
using Identity.Application.Users.Queries.GetTeacherProfile;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.SeedWork;

namespace Identity.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TeacherController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<TeacherController> _logger;

    public TeacherController(IMediator mediator, ILogger<TeacherController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Create teacher profile for current user
    /// </summary>
    [HttpPost("profile")]
    public async Task<IActionResult> CreateProfile([FromBody] CreateTeacherProfileCommand command)
    {
        try
        {
            var result = await _mediator.Send(command);
            return Ok(ApiResult<Guid>.Succeeded(result));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating teacher profile");
            return BadRequest(ApiResult<string>.Failed(ex.Message));
        }
    }

    /// <summary>
    /// Update teacher profile for current user
    /// </summary>
    [HttpPut("profile")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateTeacherProfileCommand command)
    {
        try
        {
            await _mediator.Send(command);
            return Ok(ApiResult<string>.Succeeded("Profile updated successfully"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating teacher profile");
            return BadRequest(ApiResult<string>.Failed(ex.Message));
        }
    }

    /// <summary>
    /// Get teacher profile by user ID
    /// </summary>
    [HttpGet("profile/{userId:guid}")]
    public async Task<IActionResult> GetProfile(Guid userId)
    {
        try
        {
            var query = new GetTeacherProfileQuery { UserId = userId };
            var result = await _mediator.Send(query);
            return Ok(ApiResult<GetTeacherProfileResponse>.Succeeded(result));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting teacher profile for user {UserId}", userId);
            return BadRequest(ApiResult<string>.Failed(ex.Message));
        }
    }

    /// <summary>
    /// Get current user's teacher profile
    /// </summary>
    [HttpGet("profile/me")]
    public async Task<IActionResult> GetMyProfile()
    {
        try
        {
            var query = new GetMyTeacherProfileQuery();
            var result = await _mediator.Send(query);
            return Ok(ApiResult<GetTeacherProfileResponse>.Succeeded(result));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting current user's teacher profile");
            return BadRequest(ApiResult<string>.Failed(ex.Message));
        }
    }

    /// <summary>
    /// Get all teachers with pagination
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAllTeachers([FromQuery] GetAllTeachersQuery query)
    {
        try
        {
            var result = await _mediator.Send(query);
            return Ok(ApiResult<GetAllTeachersResponse>.Succeeded(result));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all teachers");
            return BadRequest(ApiResult<string>.Failed(ex.Message));
        }
    }

    /// <summary>
    /// Search teachers by specialization
    /// </summary>
    [HttpGet("search")]
    public async Task<IActionResult> SearchTeachers([FromQuery] SearchTeachersQuery query)
    {
        try
        {
            var result = await _mediator.Send(query);
            return Ok(ApiResult<GetAllTeachersResponse>.Succeeded(result));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching teachers");
            return BadRequest(ApiResult<string>.Failed(ex.Message));
        }
    }
}
