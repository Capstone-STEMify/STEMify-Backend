using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.SeedWork;

namespace Identity.API.Controllers;

/// <summary>
/// Base controller with common functionality for all API controllers
/// </summary>
[ApiController]
[Authorize]
public abstract class BaseApiController : ControllerBase
{
    /// <summary>
    /// Get current authenticated user ID from claims
    /// </summary>
    /// <returns>User ID if authenticated, null otherwise</returns>
    protected Guid? GetCurrentUserId()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out var userGuid)
            ? null
            : userGuid;
    }

    /// <summary>
    /// Get current authenticated user ID or return Unauthorized result
    /// </summary>
    /// <returns>ActionResult with user ID or Unauthorized response</returns>
    protected ActionResult<Guid> GetCurrentUserIdOrUnauthorized()
    {
        var userId = GetCurrentUserId();
        return userId.HasValue
            ? userId.Value
            : Unauthorized(ApiResult<string>.Failed("User not authenticated", 401));
    }

    /// <summary>
    /// Create successful API result
    /// </summary>
    protected IActionResult Success<T>(T data) => Ok(ApiResult<T>.Succeeded(data));

    /// <summary>
    /// Create successful API result with message
    /// </summary>
    protected IActionResult Success(string message) => Ok(ApiResult<string>.Succeeded(message));
}
