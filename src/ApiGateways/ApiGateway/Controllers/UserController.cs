using Business.BusinessServices.UserBusiness;
using Business.Models.User;
using Infrastructure.Abstractions.Paging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Shared.SeedWork;

namespace ApiGateway.Controllers
{
    [Route("api/users")]
    [ApiController]
    //[Authorize]
    public class UserController : ControllerBase
    {
        private readonly IUserBusiness _userBusiness;

        public UserController(IUserBusiness userBusiness)
        {
            _userBusiness =
                userBusiness ?? throw new ArgumentNullException(nameof(userBusiness));
        }

        //[EnableRateLimiting("Fixed")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(string id)
        {
            var user = await _userBusiness.GetUserByIdAsync(id);
            if (user == null)
            {
                return NotFound($"User with ID {id} not found.");
            }
            return Ok(new ApiSuccessResult<UserResponse>(user));
        }

        [HttpPost]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateUser([FromBody] UserCreateRequest request)
        {
            if (request == null)
            {
                return BadRequest(new ApiErrorResult("Request body cannot be null."));
            }
            var user = await _userBusiness.CreateUserAsync(request);

            return CreatedAtAction(
                nameof(GetUserById),
                new { id = user.UserId },
                new ApiSuccessResult<UserCreateResponse>(user, message: "Successfully create user")
            );
        }

        [HttpPatch("{id}")]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateUser(
            string id,
            [FromBody] UserUpdateRequest request
        )
        {
            if (request == null)
            {
                return BadRequest(
                    new ApiErrorResult("User ID and request body cannot be null or empty.")
                );
            }

            var updatedUser = await _userBusiness.UpdateUserAsync(id, request);
            if (updatedUser == null)
            {
                return NotFound($"User with ID {id} not found.");
            }

            return Ok(
                new ApiSuccessResult<UserUpdateResponse>(
                    updatedUser,
                    message: "Successfully update user"
                )
            );
        }

        [HttpDelete("{id}")]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteUser(string id)
        {
            await _userBusiness.DeleteUserAsync(id);

            return Ok(new ApiSuccessResult<string?>(null, message: "Successfully delete user"));
        }

        [HttpGet]
        public async Task<IActionResult> GetPagedUserList([FromQuery] UserParams request)
        {
            var users = await _userBusiness.GetPagedUserListAsync(request);

            return Ok(new ApiSuccessResult<PageList<UserResponse>>(users));
        }
    }
}
