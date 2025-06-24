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
[Authorize]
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
        var result = await _mediator.Send(command);
        return Ok(ApiResult<Guid>.Succeeded(result));
    }

    /// <summary>
    /// Update student profile for current user
    /// </summary>
    [HttpPut("profile")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateStudentProfileCommand command)
    {
        await _mediator.Send(command);
        return Ok(ApiResult<string>.Succeeded("Profile updated successfully"));
    }

    /// <summary>
    /// Get student profile by user ID
    /// </summary>
    [HttpGet("profile/{userId:guid}")]
    public async Task<IActionResult> GetProfile(Guid userId)
    {
        var query = new GetStudentProfileQuery { UserId = userId };
        var result = await _mediator.Send(query);
        return Ok(ApiResult<GetStudentProfileResponse>.Succeeded(result));
    }

    /// <summary>
    /// Get current user's student profile
    /// </summary>
    [HttpGet("profile/me")]
    public async Task<IActionResult> GetMyProfile()
    {
        var query = new GetMyStudentProfileQuery();
        var result = await _mediator.Send(query);
        return Ok(ApiResult<GetStudentProfileResponse>.Succeeded(result));
    }

    /// <summary>
    /// Get all students with pagination
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<IActionResult> GetAllStudents([FromQuery] GetAllStudentsQuery query)
    {
        var result = await _mediator.Send(query);
        return Ok(ApiResult<GetAllStudentsResponse>.Succeeded(result));
    }

    /// <summary>
    /// Search students by major
    /// </summary>
    [HttpGet("search")]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<IActionResult> SearchStudents([FromQuery] SearchStudentsQuery query)
    {
        var result = await _mediator.Send(query);
        return Ok(ApiResult<GetAllStudentsResponse>.Succeeded(result));
    }

    /// <summary>
    /// Get students by age range
    /// </summary>
    [HttpGet("age-range")]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<IActionResult> GetStudentsByAgeRange(
        [FromQuery] GetStudentsByAgeRangeQuery query
    )
    {
        var result = await _mediator.Send(query);
        return Ok(ApiResult<GetAllStudentsResponse>.Succeeded(result));
    }
}
