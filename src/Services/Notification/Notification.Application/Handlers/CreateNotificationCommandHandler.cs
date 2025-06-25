using MediatR;
using Notification.Application.Commands;
using Notification.Application.Common.Interfaces;
using Shared.Protos.Notification;

namespace Notification.Application.Handlers
{
    public class CreateNotificationCommandHandler
        : IRequestHandler<CreateNotificationCommand, NotificationResponse>
    {
        private readonly INotificationUnitOfWork _unitOfWork;

        public CreateNotificationCommandHandler(INotificationUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<NotificationResponse> Handle(
            CreateNotificationCommand request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var notification = new Domain.Entities.Notification
                {
                    Title = request.Title,
                    UserId = request.UserId,
                    Message = request.Message,
                    ClickUrl = request.ClickUrl,
                };

                await _unitOfWork.Notifications.AddAsync(notification, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                var response = new NotificationResponse
                {
                    Id = notification.Id,
                    Title = notification.Title,
                    Message = notification.Message,
                    ClickUrl = notification.ClickUrl,
                    IsRead = notification.IsRead,
                    UserId = notification.UserId,
                    CreatedDate = Google.Protobuf.WellKnownTypes.Timestamp.FromDateTimeOffset(
                        notification.CreatedDate
                    ),
                    LastModifiedDate =
                        notification.LastModifiedDate != null
                            ? Google.Protobuf.WellKnownTypes.Timestamp.FromDateTimeOffset(
                                notification.LastModifiedDate.Value
                            )
                            : null,
                };

                return response;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while creating the notification: {ex.Message}",
                    ex
                );
            }
        }
    }
}
