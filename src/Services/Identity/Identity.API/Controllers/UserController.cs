using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Identity.Application.Common.Models;
using Identity.Application.Common.Models.Auth;
using Identity.Application.Common.Models.Users;
using Identity.Application.Users.Commands.ChangePassword;
using Identity.Application.Users.Commands.CreateUser;
using Identity.Application.Users.Commands.DeleteUser;
using Identity.Application.Users.Commands.UpdateUser;
using Identity.Application.Users.Queries.GetActiveUsersQuery;
using Identity.Application.Users.Queries.GetStudentsByAgeRange;
using Identity.Application.Users.Queries.GetStudentsByMajor;
using Identity.Application.Users.Queries.GetTeachersBySpecialization;
using Identity.Application.Users.Queries.GetUserInfo;
using Identity.Application.Users.Queries.GetUserInfoFromClaims;
using Identity.Application.Users.Queries.GetUsersByType;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.SeedWork;

namespace Identity.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UserController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<UserController> _logger;

    public UserController(IMediator mediator, ILogger<UserController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Create a new user (Admin only)
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(ApiResult<Guid>.Succeeded(result, "User created successfully", 201));
    }

    /// <summary>
    /// Get user information by ID
    /// </summary>
    [HttpGet("{userId:guid}")]
    public async Task<IActionResult> GetUserInfo([FromRoute] Guid userId)
    {
        var query = new GetUserInfoQuery(userId);
        var result = await _mediator.Send(query);
        return Ok(ApiResult<UserInfoDto>.Succeeded(result));
    }

    /// <summary>
    /// Get current user's information
    /// </summary>
    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentUserInfo()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out var userGuid))
        {
            return Unauthorized(ApiResult<string>.Failed("User not authenticated", 401));
        }

        var query = new GetUserInfoQuery(userGuid);
        var result = await _mediator.Send(query);
        return Ok(ApiResult<UserInfoDto>.Succeeded(result));
    }

    /// <summary>
    /// Get user information from claims (OAuth userinfo endpoint style)
    /// </summary>
    [HttpGet("userinfo")]
    public async Task<IActionResult> GetUserInfoFromClaims()
    {
        var subjectId =
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.FindFirst("sub")?.Value;

        if (string.IsNullOrEmpty(subjectId))
        {
            return Unauthorized(ApiResult<string>.Failed("Subject claim not found", 401));
        }

        // Extract scopes from claims (if available)
        var scopes =
            User.FindAll("scope")?.Select(c => c.Value).ToList()
            ?? new List<string> { "profile", "email" };

        var query = new GetUserInfoFromClaimsQuery { SubjectId = subjectId, Scopes = scopes };

        var result = await _mediator.Send(query);
        return Ok(ApiResult<UserInfoResponseDto>.Succeeded(result));
    }

    /// <summary>
    /// Get all active users with TPT polymorphic data (Admin only)
    /// </summary>
    [HttpGet("active")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetActiveUsers([FromQuery] string? userType = null)
    {
        var query = new GetActiveUsersQuery { UserType = userType };
        var result = await _mediator.Send(query);
        return Ok(ApiResult<IEnumerable<ActiveUserDto>>.Succeeded(result));
    }

    /// <summary>
    /// Update user information (Admin only)
    /// </summary>
    [HttpPut("{userId:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateUser(
        [FromRoute] Guid userId,
        [FromBody] UpdateUserRequest request
    )
    {
        var command = new UpdateUserCommand
        {
            UserId = userId,
            //Email = request.Email,
            //UserName = request.UserName,
            //FullName = request.FullName,
        };

        var result = await _mediator.Send(command);
        return Ok(ApiResult<bool>.Succeeded(result, "User updated successfully"));
    }

    /// <summary>
    /// Delete user (soft delete - Admin only)
    /// </summary>
    [HttpDelete("{userId:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteUser([FromRoute] Guid userId)
    {
        var command = new DeleteUserCommand(userId);
        var result = await _mediator.Send(command);
        return Ok(ApiResult<bool>.Succeeded(result, "User deleted successfully"));
    }

    /// <summary>
    /// Change user password
    /// </summary>
    [HttpPut("{userId:guid}/password")]
    public async Task<IActionResult> ChangePassword(
        [FromRoute] Guid userId,
        [FromBody] ChangePasswordRequest request
    )
    {
        // Verify the current user can change this password (either admin or the user themselves)
        var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var isAdmin = User.IsInRole("Admin");

        if (!isAdmin && currentUserId != userId.ToString())
        {
            return Forbid();
        }

        var command = new ChangePasswordCommand
        {
            UserId = userId,
            CurrentPassword = request.CurrentPassword,
            NewPassword = request.NewPassword,
        };

        var result = await _mediator.Send(command);
        return Ok(ApiResult<bool>.Succeeded(result, "Password changed successfully"));
    }

    /// <summary>
    /// Check if user exists by email (Public endpoint)
    /// </summary>
    [HttpGet("exists")]
    [AllowAnonymous]
    public async Task<IActionResult> CheckUserExists(
        [FromQuery, Required, EmailAddress] string email
    )
    {
        // TODO: Implement CheckUserExistsQuery
        _logger.LogInformation("Check user exists request for email {Email}", email);

        // Placeholder response
        return Ok(ApiResult<bool>.Succeeded(false, "User existence check not yet implemented"));
    }

    /// <summary>
    /// Get user roles (Admin only)
    /// </summary>
    [HttpGet("{userId:guid}/roles")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetUserRoles([FromRoute] Guid userId)
    {
        // TODO: Implement GetUserRolesQuery
        _logger.LogInformation("Get user roles request for user {UserId}", userId);

        // Placeholder response
        return Ok(
            ApiResult<IEnumerable<string>>.Succeeded(
                new[] { "User" },
                "User roles feature not yet implemented"
            )
        );
    }

    /// <summary>
    /// Get users by type with filtering (Admin only)
    /// </summary>
    [HttpGet("by-type/{userType}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetUsersByType(
        [FromRoute] string userType,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10
    )
    {
        var query = new GetUsersByTypeQuery
        {
            UserType = userType,
            Page = page,
            PageSize = pageSize,
        };
        var result = await _mediator.Send(query);
        return Ok(ApiResult<PagedResult<UserSummaryDto>>.Succeeded(result));
    }

    /// <summary>
    /// Get teachers by specialization (Admin only)
    /// </summary>
    [HttpGet("teachers/by-specialization")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetTeachersBySpecialization(
        [FromQuery] string specialization,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10
    )
    {
        var query = new GetTeachersBySpecializationQuery
        {
            Specialization = specialization,
            Page = page,
            PageSize = pageSize,
        };
        var result = await _mediator.Send(query);
        return Ok(ApiResult<PagedResult<TeacherSummaryDto>>.Succeeded(result));
    }

    /// <summary>
    /// Get students by major (Admin/Teacher only)
    /// </summary>
    [HttpGet("students/by-major")]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<IActionResult> GetStudentsByMajor(
        [FromQuery] string major,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10
    )
    {
        var query = new GetStudentsByMajorQuery
        {
            Major = major,
            Page = page,
            PageSize = pageSize,
        };
        var result = await _mediator.Send(query);
        return Ok(ApiResult<PagedResult<StudentSummaryDto>>.Succeeded(result));
    }

    /// <summary>
    /// Get students by age range (Admin/Teacher only)
    /// </summary>
    [HttpGet("students/by-age-range")]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<IActionResult> GetStudentsByAgeRange(
        [FromQuery] int minAge,
        [FromQuery] int maxAge,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10
    )
    {
        var query = new GetStudentsByAgeRangeQuery
        {
            MinAge = minAge,
            MaxAge = maxAge,
            Page = page,
            PageSize = pageSize,
        };
        var result = await _mediator.Send(query);
        return Ok(ApiResult<PagedResult<StudentSummaryDto>>.Succeeded(result));
    }
}

/// <summary>
/// Request model for updating user information
/// </summary>
public class UpdateUserRequest
{
    [EmailAddress(ErrorMessage = "Invalid email format")]
    public string? Email { get; set; }

    [StringLength(
        50,
        MinimumLength = 3,
        ErrorMessage = "Username must be between 3 and 50 characters"
    )]
    [RegularExpression(
        @"^[a-zA-Z0-9._-]+$",
        ErrorMessage = "Username can only contain letters, numbers, dots, underscores and hyphens"
    )]
    public string? UserName { get; set; }

    [StringLength(100, ErrorMessage = "Full name cannot be more than 100 characters")]
    public string? FullName { get; set; }
}

/// <summary>
/// Request model for changing password
/// </summary>
public class ChangePasswordRequest
{
    [Required(ErrorMessage = "Current password is required")]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "New password is required")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters")]
    [RegularExpression(
        @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)",
        ErrorMessage = "Password must contain at least one uppercase letter, one lowercase letter and one digit"
    )]
    public string NewPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password confirmation is required")]
    [Compare(
        nameof(NewPassword),
        ErrorMessage = "Password confirmation does not match the new password"
    )]
    public string ConfirmPassword { get; set; } = string.Empty;
}
