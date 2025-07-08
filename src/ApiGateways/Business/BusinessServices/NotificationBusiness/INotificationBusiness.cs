using Business.Models.Notification;
using Infrastructure.Abstractions.Paging;

namespace Business.BusinessServices.NotificationBusiness
{
    public interface INotificationBusiness
    {
        Task<NotificationResponse> GetNotificationByIdAsync(int notificationId);
        Task<List<NotificationResponse>> GetAllNotificationsAsync();
        Task<NotificationResponse> CreateNotificationAsync(NotificationCreateRequest request);
        Task<NotificationResponse> UpdateNotificationAsync(
            int id,
            NotificationUpdateRequest request
        );
        Task DeleteNotificationAsync(int id);
        Task<PageList<NotificationResponse>> GetPagedNotificationListAsync(
            NotificationParams request
        );
    }
}
