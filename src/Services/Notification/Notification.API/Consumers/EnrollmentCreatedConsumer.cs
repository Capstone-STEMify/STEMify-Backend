using EventBus.Messages;
using MassTransit;
using MediatR;
using Notification.Application.Commands;

namespace Notification.API.Consumers
{
    public class EnrollmentCreatedConsumer : IConsumer<EnrollmentCreatedEvent>
    {
        private readonly IMediator _mediator;
        private readonly ILogger<EnrollmentCreatedConsumer> _logger;
        public EnrollmentCreatedConsumer(IMediator mediator, ILogger<EnrollmentCreatedConsumer> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }
        public async Task Consume(ConsumeContext<EnrollmentCreatedEvent> context)
        {
            _logger.LogInformation(
                "EnrollemtCreatedConsumer: Consuming enrollment created with ID {Id}",
                context.Message.Id
            );

            var request = context.Message;
            var command = new CreateNotificationCommand
            {
                Title = "New Classroom Enrollment",
                UserId = request.StudentId,
                Message = $"You’ve been added to the classroom \"{request.ClassroomName}\".\n Click to view the classroom details and get started!\r\n.",
                ClickUrl = $"/classrooms/{request.ClassroomId}"
            };

            await _mediator.Send(command);
        }
    }
}
