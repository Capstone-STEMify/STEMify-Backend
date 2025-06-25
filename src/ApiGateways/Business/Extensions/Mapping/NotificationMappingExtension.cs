using Business.Models.Notification;
using Infrastructure.Abstractions.Paging;
using Shared.Protos.Notification;

namespace Business.Extensions.Mapping
{
    public static class NotificationMappingExtension
    {
        // Mapping from GRPC Response to Domain Model
        public static Models.Notification.NotificationResponse ToNotificationResponse(
            this Shared.Protos.Notification.NotificationResponse grpcNotificationModel
        )
        {
            if (grpcNotificationModel == null)
            {
                throw new ArgumentNullException(
                    nameof(grpcNotificationModel),
                    "GRPC Notification model cannot be null"
                );
            }
            return new Models.Notification.NotificationResponse
            {
                Id = grpcNotificationModel.Id,
                Title = grpcNotificationModel.Title,
                UserId = grpcNotificationModel.UserId,
                Message = grpcNotificationModel.Message,
                IsRead = grpcNotificationModel.IsRead,
                ClickUrl = grpcNotificationModel.ClickUrl,
                CreatedDate = grpcNotificationModel.CreatedDate.ToDateTimeOffset(),
                LastModifiedDate = grpcNotificationModel.LastModifiedDate.ToDateTimeOffset(),
            };
        }

        public static PageList<Models.Notification.NotificationResponse> ToPagedNotificationResponse(
            this PagedNotificationList grpcPagedNotificationsResponse
        )
        {
            if (grpcPagedNotificationsResponse == null)
            {
                throw new ArgumentNullException(
                    nameof(grpcPagedNotificationsResponse),
                    "GRPC Paged Notifications response cannot be null"
                );
            }
            var items = grpcPagedNotificationsResponse
                .Notifications.Select(c => c.ToNotificationResponse())
                .ToList();
            return new PageList<Models.Notification.NotificationResponse>(
                items,
                grpcPagedNotificationsResponse.PageNumber,
                grpcPagedNotificationsResponse.PageSize,
                grpcPagedNotificationsResponse.TotalCount
            );
        }

        // Mapping from Request Model to GRPC request

        public static CreateNotificationRequest ToCreateNotificationRequest(
            this NotificationCreateRequest notificationCreate
        )
        {
            if (notificationCreate == null)
            {
                throw new ArgumentNullException(
                    nameof(notificationCreate),
                    "Notification create request cannot be null"
                );
            }
            return new CreateNotificationRequest
            {
                Title = notificationCreate.Title,
                UserId = notificationCreate.UserId,
                Message = notificationCreate.Message,
                ClickUrl = notificationCreate.ClickUrl,
            };
        }

        public static QueryNotificationsRequest ToGetNotificationsRequest(
            this NotificationParams notificationParams
        )
        {
            if (notificationParams == null)
            {
                throw new ArgumentNullException(
                    nameof(notificationParams),
                    "Notification parameters cannot be null"
                );
            }
            return new QueryNotificationsRequest
            {
                PageNumber = notificationParams.PageNumber,
                PageSize = notificationParams.PageSize,
                Search = notificationParams.Search ?? string.Empty,
                OrderBy = notificationParams.OrderBy?.ToLower() ?? string.Empty,
                UserId = notificationParams.UserId ?? string.Empty,
                IsRead = notificationParams.IsRead,
            };
        }

        public static UpdateNotificationRequest ToUpdateNotificationRequest(
            this NotificationUpdateRequest notificationUpdate
        )
        {
            if (notificationUpdate == null)
            {
                throw new ArgumentNullException(
                    nameof(notificationUpdate),
                    "Notification update request cannot be null"
                );
            }
            return new UpdateNotificationRequest
            {
                Title = notificationUpdate.Title,
                Message = notificationUpdate.Message,
                ClickUrl = notificationUpdate.ClickUrl,
                IsRead = notificationUpdate.IsRead,
            };
        }
    }
}
