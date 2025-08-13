using Identity.API.Controllers.Models;
using Identity.Application.Common.Models;
using Identity.Application.Users.Commands.CreateStudentProfile;
using Identity.Application.Users.Commands.UpdateStudentMajor;
using Identity.Application.Users.Commands.UpdateStudentProfile;
using Identity.Application.Users.Queries.GetAllStudents;
using Identity.Application.Users.Queries.GetStudentAge;
using Identity.Application.Users.Queries.GetStudentProfile;
using Identity.Application.Users.Queries.GetStudentProfileCompletion;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.SeedWork;

namespace Identity.API.Controllers;

[Route("api/[controller]")]
public class StudentController(IMediator mediator) : BaseApiController
{
    /// <summary>
    /// Create student profile for current user
    /// </summary>
    [HttpPost("profile")]
    public async Task<IActionResult> CreateProfile([FromBody] CreateStudentProfileCommand command)
    {
        var result = await mediator.Send(command);
        return Ok(ApiResult<Guid>.Succeeded(result));
    }

    /// <summary>
    /// Update student profile for current user - TPT compatible
    /// </summary>
    [HttpPut("profile")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateStudentProfileCommand command)
    {
        var userIdResult = GetCurrentUserIdOrUnauthorized();
        if (userIdResult.Result != null)
            return userIdResult.Result;

        command.UserId = userIdResult.Value;
        await mediator.Send(command);
        return Success("Student profile updated successfully");
    }

    /// <summary>
    /// Get student profile by user ID
    /// </summary>
    [HttpGet("profile/{userId:guid}")]
    public async Task<IActionResult> GetProfile(Guid userId)
    {
        var query = new GetStudentProfileQuery { UserId = userId };
        var result = await mediator.Send(query);
        return Ok(ApiResult<GetStudentProfileResponse>.Succeeded(result));
    }

    /// <summary>
    /// Get current user's student profile
    /// </summary>
    [HttpGet("profile/me")]
    public async Task<IActionResult> GetMyProfile()
    {
        var userIdResult = GetCurrentUserIdOrUnauthorized();
        if (userIdResult.Result != null)
            return userIdResult.Result;

        var query = new GetStudentProfileQuery { UserId = userIdResult.Value };
        var result = await mediator.Send(query);
        return Success(result);
    }

    /// <summary>
    /// Get all students with pagination
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<IActionResult> GetAllStudents([FromQuery] GetAllStudentsQuery query)
    {
        var result = await mediator.Send(query);
        return Ok(ApiResult<GetAllStudentsResponse>.Succeeded(result));
    }

    /// <summary>
    /// Search students by major and search term
    /// </summary>
    [HttpGet("search")]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<IActionResult> SearchStudents(
        [FromQuery] Identity.Application.Users.Queries.SearchStudents.SearchStudentsQuery query
    )
    {
        var result = await mediator.Send(query);
        return Ok(
            ApiResult<
                PagedResult<Identity.Application.Common.Models.Users.StudentSummaryDto>
            >.Succeeded(result)
        );
    }

    /// <summary>
    /// Get students by age range
    /// </summary>
    [HttpGet("age-range")]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<IActionResult> GetStudentsByAgeRange(
        [FromQuery]
            Identity.Application.Users.Queries.GetStudentsByAgeRange.GetStudentsByAgeRangeQuery query
    )
    {
        var result = await mediator.Send(query);
        return Ok(
            ApiResult<
                PagedResult<Identity.Application.Common.Models.Users.StudentSummaryDto>
            >.Succeeded(result)
        );
    }

    /// <summary>
    /// Update student major
    /// </summary>
    [HttpPut("major")]
    public async Task<IActionResult> UpdateMajor([FromBody] UpdateStudentMajorRequest request)
    {
        var userIdResult = GetCurrentUserIdOrUnauthorized();
        if (userIdResult.Result != null)
            return userIdResult.Result;

        var command = new UpdateStudentMajorCommand
        {
            UserId = userIdResult.Value,
            Major = request.Major,
        };

        await mediator.Send(command);
        return Success("Major updated successfully");
    }

    /// <summary>
    /// Get student profile completion status
    /// </summary>
    [HttpGet("profile/completion-status")]
    public async Task<IActionResult> GetProfileCompletionStatus()
    {
        var userIdResult = GetCurrentUserIdOrUnauthorized();
        if (userIdResult.Result != null)
            return userIdResult.Result;

        var query = new GetStudentProfileCompletionQuery { UserId = userIdResult.Value };
        var result = await mediator.Send(query);
        return Success(result);
    }

    /// <summary>
    /// Get current student's age
    /// </summary>
    [HttpGet("age")]
    public async Task<IActionResult> GetAge()
    {
        var userIdResult = GetCurrentUserIdOrUnauthorized();
        if (userIdResult.Result != null)
            return userIdResult.Result;

        var query = new GetStudentAgeQuery { UserId = userIdResult.Value };
        var result = await mediator.Send(query);
        return Success(result);
    }
}
