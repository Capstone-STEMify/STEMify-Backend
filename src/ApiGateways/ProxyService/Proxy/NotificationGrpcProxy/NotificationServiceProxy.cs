using Google.Protobuf.WellKnownTypes;
using ProxyService.Proxy.Base;
using Shared.Protos.Notification;

namespace ProxyService.Proxy.NotificationGrpcProxy
{
    public class NotificationServiceProxy : BaseProxy, INotificationServiceProxy
    {
        private readonly NotificationService.NotificationServiceClient _notificationClient;

        public NotificationServiceProxy(
            NotificationService.NotificationServiceClient notificationClient
        )
            : base(typeof(NotificationServiceProxy))
        {
            _notificationClient =
                notificationClient ?? throw new ArgumentNullException(nameof(notificationClient));
        }

        public async Task<NotificationResponse> GetNotificationByIdAsync(int notificationId)
        {
            var request = new GetNotificationRequest { Id = notificationId };
            var response = await _notificationClient.GetNotificationAsync(request);

            return response;
        }

        public async Task<NotificationResponse> CreateNotificationAsync(
            CreateNotificationRequest request
        )
        {
            var response = await _notificationClient.CreateNotificationAsync(request);

            return response;
        }

        public async Task<NotificationResponse> UpdateNotificationAsync(
            UpdateNotificationRequest request
        )
        {
            var response = await _notificationClient.UpdateNotificationAsync(request);

            return response;
        }

        public async Task DeleteNotificationAsync(int notificationId)
        {
            var request = new DeleteNotificationRequest { Id = notificationId };

            await _notificationClient.DeleteNotificationAsync(request);
        }

        public async Task<NotificationList> GetAllNotificationsAsync()
        {
            var request = new Empty();
            var response = await _notificationClient.ListNotificationsAsync(request);

            return response;
        }

        public async Task<PagedNotificationList> GetPagedNotificationList(
            QueryNotificationsRequest request
        )
        {
            var response = await _notificationClient.QueryNotificationsAsync(request);

            return response;
        }
    }
}
