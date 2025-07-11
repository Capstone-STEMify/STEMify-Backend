using Business.BusinessServices.NotificationBusiness;
using Business.Models.Notification;
using Infrastructure.Abstractions.Paging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Shared.SeedWork;

namespace ApiGateway.Controllers
{
    // ⚠️ TESTING: Temporarily commented out for Classroom-only testing
    /*
    [Route("api/notifications")]
    [ApiController]
    [Authorize]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationBusiness _notificationBusiness;

        public NotificationController(INotificationBusiness notificationBusiness)
        {
            _notificationBusiness =
                notificationBusiness
                ?? throw new ArgumentNullException(nameof(notificationBusiness));
        }

        [EnableRateLimiting("Fixed")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetNotificationById(int id)
        {
            var notification = await _notificationBusiness.GetNotificationByIdAsync(id);
            if (notification == null)
            {
                return NotFound($"Notification with ID {id} not found.");
            }
            return Ok(new ApiSuccessResult<NotificationResponse>(notification));
        }

        [HttpPost]
        public async Task<IActionResult> CreateNotification(
            [FromBody] NotificationCreateRequest request
        )
        {
            if (request == null)
            {
                return BadRequest(new ApiErrorResult("Request body cannot be null."));
            }
            var notification = await _notificationBusiness.CreateNotificationAsync(request);

            return CreatedAtAction(
                nameof(GetNotificationById),
                new { id = notification.Id },
                new ApiSuccessResult<NotificationResponse>(
                    notification,
                    message: "Successfully create notification"
                )
            );
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateNotification(
            int id,
            [FromBody] NotificationUpdateRequest request
        )
        {
            if (request == null)
            {
                return BadRequest(
                    new ApiErrorResult("Notification ID and request body cannot be null or empty.")
                );
            }

            var updatedNotification = await _notificationBusiness.UpdateNotificationAsync(
                id,
                request
            );
            if (updatedNotification == null)
            {
                return NotFound($"Notification with ID {id} not found.");
            }

            return Ok(
                new ApiSuccessResult<NotificationResponse>(
                    updatedNotification,
                    message: "Successfully update notification"
                )
            );
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteNotification(int id)
        {
            await _notificationBusiness.DeleteNotificationAsync(id);

            return Ok(
                new ApiSuccessResult<string?>(null, message: "Successfully delete notification")
            );
        }

        [HttpGet]
        public async Task<IActionResult> GetPagedNotificationList(
            [FromQuery] NotificationParams request
        )
        {
            var notifications = await _notificationBusiness.GetPagedNotificationListAsync(request);

            return Ok(new ApiSuccessResult<PageList<NotificationResponse>>(notifications));
        }
    }
    */
}
