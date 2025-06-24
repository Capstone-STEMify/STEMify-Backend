using Shared.Protos.Notification;

namespace ProxyService.Proxy.NotificationGrpcProxy
{
    public interface INotificationServiceProxy
    {
        Task<NotificationResponse> GetNotificationByIdAsync(int lessonId);
        Task<NotificationResponse> CreateNotificationAsync(CreateNotificationRequest request);
        Task<NotificationResponse> UpdateNotificationAsync(UpdateNotificationRequest request);
        Task DeleteNotificationAsync(int lessonId);
        Task<NotificationList> GetAllNotificationsAsync();
        Task<PagedNotificationList> GetPagedNotificationList(QueryNotificationsRequest request);
    }
}
