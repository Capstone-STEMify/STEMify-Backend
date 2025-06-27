using FirebaseAdmin.Messaging;
using Notification.Application.Common.Interfaces.Services;
using Notification.Domain.Entities;

namespace Notification.Infrastructure.Services
{
    public class FCMNotificationService : IFCMNotificationService
    {
        private readonly FirebaseMessaging _messaging;

        public FCMNotificationService()
        {
            _messaging = FirebaseMessaging.DefaultInstance;
        }

        public async Task<bool> SendNotificationAsync(FCMessage fcMessage)
        {
            // Multicast message to multiple device incase one user have many devices
            var message = new MulticastMessage()
            {
                Tokens = fcMessage.tokens,
                Notification = new FirebaseAdmin.Messaging.Notification()   
                {
                    Title = fcMessage.title,
                    Body = fcMessage.body,
                },
                Data = fcMessage.data
            };

            // Multicast message to specified device
            var response = await _messaging.SendEachForMulticastAsync(message);

            if (response.FailureCount > 0)
            {
                return false;
            }

            return true;
        }
    }
}
