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
                Title = "You’ve Enrolled in a New Course",
                UserId = request.StudentId,
                Message = $"Welcome to **{request.CourseTitle}**. \n" +
                          $"Start your learning journey now!",
                ClickUrl = $"api/courses/{request.CourseId}"
            };

            await _mediator.Send(command);
        }
    }
}
