using EventBus.Messages;
using MassTransit;
using MediatR;
using Notification.Application.Commands;

namespace Notification.API.Consumers
{
    public class CourseCompletedConsumer : IConsumer<CourseCompletedEvent>
    {
        private readonly IMediator _mediator;
        private readonly ILogger<CourseCompletedConsumer> _logger;
        public CourseCompletedConsumer(IMediator mediator, ILogger<CourseCompletedConsumer> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }
        public async Task Consume(ConsumeContext<CourseCompletedEvent> context)
        {
            _logger.LogInformation(
                "Course Completed Consumer: Consuming course completed with enrollment ID {Id}",
                context.Message.Id
            );

            var request = context.Message;
            var command = new CreateNotificationCommand
            {
                Title = "Course Completed!",
                UserId = request.StudentId,
                Message = $"Congratulations! You've successfully completed the course **{request.CourseTitle}**. \n" +
                          $"Take a moment to celebrate your achievement and explore what's next on your learning path.",
                ClickUrl = $"/api/courses/{request.CourseId}"
            };

            await _mediator.Send(command);
        }
    }
}
