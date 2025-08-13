using Identity.API.Controllers.Models;
using Identity.Application.Common.Models;
using Identity.Application.Users.Commands.CreateTeacherProfile;
using Identity.Application.Users.Commands.UpdateTeacherProfile;
using Identity.Application.Users.Commands.UpdateTeacherSpecialization;
using Identity.Application.Users.Queries.GetAllTeachers;
using Identity.Application.Users.Queries.GetTeacherProfile;
using Identity.Application.Users.Queries.GetTeacherProfileCompletion;
using Identity.Application.Users.Queries.GetTeachersBySpecialization;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.SeedWork;

namespace Identity.API.Controllers;

[Route("api/[controller]")]
public class TeacherController(IMediator mediator) : BaseApiController
{
    /// <summary>
    /// Create teacher profile for current user
    /// </summary>
    [HttpPost("profile")]
    public async Task<IActionResult> CreateProfile([FromBody] CreateTeacherProfileCommand command)
    {
        var result = await mediator.Send(command);
        return Ok(ApiResult<Guid>.Succeeded(result));
    }

    /// <summary>
    /// Update teacher profile for current user - TPT compatible
    /// </summary>
    [HttpPut("profile")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateTeacherProfileCommand command)
    {
        var userIdResult = GetCurrentUserIdOrUnauthorized();
        if (userIdResult.Result != null)
            return userIdResult.Result;

        command.UserId = userIdResult.Value;
        await mediator.Send(command);
        return Success("Teacher profile updated successfully");
    }

    /// <summary>
    /// Get teacher profile by user ID
    /// </summary>
    [HttpGet("profile/{userId:guid}")]
    public async Task<IActionResult> GetProfile(Guid userId)
    {
        var query = new GetTeacherProfileQuery { UserId = userId };
        var result = await mediator.Send(query);
        return Ok(ApiResult<GetTeacherProfileResponse>.Succeeded(result));
    }

    /// <summary>
    /// Get current user's teacher profile
    /// </summary>
    [HttpGet("profile/me")]
    public async Task<IActionResult> GetMyProfile()
    {
        var userIdResult = GetCurrentUserIdOrUnauthorized();
        if (userIdResult.Result != null)
            return userIdResult.Result;

        var query = new GetTeacherProfileQuery { UserId = userIdResult.Value };
        var result = await mediator.Send(query);
        return Success(result);
    }

    /// <summary>
    /// Get all teachers with pagination
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAllTeachers([FromQuery] GetAllTeachersQuery query)
    {
        var result = await mediator.Send(query);
        return Ok(ApiResult<GetAllTeachersResponse>.Succeeded(result));
    }

    /// <summary>
    /// Search teachers by specialization
    /// </summary>
    [HttpGet("search")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> SearchTeachers(
        [FromQuery] GetTeachersBySpecializationQuery query
    )
    {
        var result = await mediator.Send(query);
        return Ok(
            ApiResult<
                PagedResult<Identity.Application.Common.Models.Users.TeacherSummaryDto>
            >.Succeeded(result)
        );
    }

    /// <summary>
    /// Update teacher specialization
    /// </summary>
    [HttpPut("specialization")]
    public async Task<IActionResult> UpdateSpecialization(
        [FromBody] UpdateTeacherSpecializationRequest request
    )
    {
        var userIdResult = GetCurrentUserIdOrUnauthorized();
        if (userIdResult.Result != null)
            return userIdResult.Result;

        var command = new UpdateTeacherSpecializationCommand
        {
            UserId = userIdResult.Value,
            Specialization = request.Specialization,
        };

        await mediator.Send(command);
        return Success("Specialization updated successfully");
    }

    /// <summary>
    /// Get teacher profile completion status
    /// </summary>
    [HttpGet("profile/completion-status")]
    public async Task<IActionResult> GetProfileCompletionStatus()
    {
        var userIdResult = GetCurrentUserIdOrUnauthorized();
        if (userIdResult.Result != null)
            return userIdResult.Result;

        var query = new GetTeacherProfileCompletionQuery { UserId = userIdResult.Value };
        var result = await mediator.Send(query);
        return Success(result);
    }
}
