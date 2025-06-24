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
        var result = await _mediator.Send(command);
        return Ok(ApiResult<Guid>.Succeeded(result));
    }

    /// <summary>
    /// Update teacher profile for current user
    /// </summary>
    [HttpPut("profile")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateTeacherProfileCommand command)
    {
        await _mediator.Send(command);
        return Ok(ApiResult<string>.Succeeded("Profile updated successfully"));
    }

    /// <summary>
    /// Get teacher profile by user ID
    /// </summary>
    [HttpGet("profile/{userId:guid}")]
    public async Task<IActionResult> GetProfile(Guid userId)
    {
        var query = new GetTeacherProfileQuery { UserId = userId };
        var result = await _mediator.Send(query);
        return Ok(ApiResult<GetTeacherProfileResponse>.Succeeded(result));
    }

    /// <summary>
    /// Get current user's teacher profile
    /// </summary>
    [HttpGet("profile/me")]
    public async Task<IActionResult> GetMyProfile()
    {
        var query = new GetMyTeacherProfileQuery();
        var result = await _mediator.Send(query);
        return Ok(ApiResult<GetTeacherProfileResponse>.Succeeded(result));
    }

    /// <summary>
    /// Get all teachers with pagination
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAllTeachers([FromQuery] GetAllTeachersQuery query)
    {
        var result = await _mediator.Send(query);
        return Ok(ApiResult<GetAllTeachersResponse>.Succeeded(result));
    }

    /// <summary>
    /// Search teachers by specialization
    /// </summary>
    [HttpGet("search")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> SearchTeachers([FromQuery] SearchTeachersQuery query)
    {
        var result = await _mediator.Send(query);
        return Ok(ApiResult<GetAllTeachersResponse>.Succeeded(result));
    }
}
