using Business.Extensions.Mapping;
using Business.Models.Notification;
using Caching.Cache;
using Infrastructure.Abstractions.Paging;
using Microsoft.Extensions.Logging;
using ProxyService.Proxy.NotificationGrpcProxy;

namespace Business.BusinessServices.NotificationBusiness
{
    public class NotificationBusiness : INotificationBusiness
    {
        private readonly ICacheRedis _cache;
        private readonly INotificationServiceProxy _notificationServiceProxy;
        private readonly ILogger<NotificationBusiness> _logger;

        public NotificationBusiness(
            ICacheRedis cache,
            INotificationServiceProxy notificationServiceProxy,
            ILogger<NotificationBusiness> logger
        )
        {
            _cache = cache;
            _notificationServiceProxy = notificationServiceProxy;
            _logger = logger;
        }

        public async Task<NotificationResponse> GetNotificationByIdAsync(int id)
        {
            var cacheKey = $"{CacheKeys.Key_Notification_By_Id}{id}";
            NotificationResponse notification = null;
            await _cache.ClearAsync(cacheKey);
            try
            {
                notification = await _cache.GetAsync<NotificationResponse>(cacheKey);
                if (notification != null)
                {
                    _logger.LogInformation(
                        "Returned notification {NotificationId} from cache.",
                        id
                    );
                    return notification;
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Redis unavailable or failed on GetAsync for notification {NotificationId}.",
                    id
                );
            }
            var notificationGrpcResponse = await _notificationServiceProxy.GetNotificationByIdAsync(
                id
            );
            notification = notificationGrpcResponse.ToNotificationResponse();

            if (notification == null)
            {
                _logger.LogWarning("Notification {NotificationId} not found.", id);
                throw new Exception("Notification not found");
            }

            try
            {
                await _cache.SetAsync(cacheKey, notification, TimeSpan.FromDays(1));
                _logger.LogInformation("Cached notification {NotificationId}.", id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Failed to cache notification {NotificationId}. Continuing without caching.",
                    id
                );
            }

            return notification;
        }

        public async Task<List<NotificationResponse>> GetAllNotificationsAsync()
        {
            try
            {
                var result = await _notificationServiceProxy.GetAllNotificationsAsync();
                _logger.LogInformation(
                    "Fetched {Count} notifications from gRPC.",
                    result.Notifications.Count
                );

                if (result.Notifications.Count == 0)
                {
                    _logger.LogInformation("No notifications found.");
                    return new List<NotificationResponse>();
                }

                var notifications = result
                    .Notifications.Select(c => c.ToNotificationResponse())
                    .ToList();

                return notifications;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetAllNotificationsAsync");
                throw;
            }
        }

        public async Task<NotificationResponse> CreateNotificationAsync(
            NotificationCreateRequest request
        )
        {
            try
            {
                _logger.LogInformation("Creating notification with title: {Title}", request.Title);
                var notificationCreateRequest = request.ToCreateNotificationRequest();

                var result = await _notificationServiceProxy.CreateNotificationAsync(
                    notificationCreateRequest
                );
                _logger.LogInformation("Created notification {NotificationId}.", result.Id);

                var response = result.ToNotificationResponse();

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in CreateNotificationAsync");
                throw;
            }
        }

        public async Task<NotificationResponse> UpdateNotificationAsync(
            int id,
            NotificationUpdateRequest request
        )
        {
            var notificationUpdateRequest = request.ToUpdateNotificationRequest();
            notificationUpdateRequest.Id = id;

            var updatedNotification = await _notificationServiceProxy.UpdateNotificationAsync(
                notificationUpdateRequest
            );
            _logger.LogInformation(
                "Updated notification {NotificationId} via gRPC.",
                updatedNotification.Id
            );

            var response = updatedNotification.ToNotificationResponse();
            try
            {
                var cacheKey = $"{CacheKeys.Key_Notification_By_Id}{updatedNotification.Id}";
                await _cache.SetAsync(cacheKey, response, TimeSpan.FromDays(1));
                _logger.LogInformation(
                    "Updated cache for notification {NotificationId}.",
                    updatedNotification.Id
                );
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Failed to update cache for notification {NotificationId}.",
                    updatedNotification.Id
                );
            }

            return response;
        }

        public async Task DeleteNotificationAsync(int id)
        {
            await _notificationServiceProxy.DeleteNotificationAsync(id);
            _logger.LogInformation("Deleted notification {NotificationId} via gRPC.", id);

            try
            {
                var cacheKey = $"{CacheKeys.Key_Notification_By_Id}{id}";
                await _cache.ClearAsync(cacheKey);
                _logger.LogInformation("Cleared cache for notification {NotificationId}.", id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Failed to clear cache for notification {NotificationId}.",
                    id
                );
            }
        }

        public async Task<PageList<NotificationResponse>> GetPagedNotificationListAsync(
            NotificationParams request
        )
        {
            try
            {
                var pagedRequest = request.ToGetNotificationsRequest();
                var result = await _notificationServiceProxy.GetPagedNotificationList(pagedRequest);
                _logger.LogInformation(
                    "Fetched paged notification list with {Count} notifications.",
                    result.TotalCount
                );

                return result.ToPagedNotificationResponse();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetPagedNotificationList");
                throw;
            }
        }
    }
}
