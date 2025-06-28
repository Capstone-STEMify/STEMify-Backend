using EventBus.Messages;
using MassTransit;
using MediatR;
using Notification.Application.Commands;

namespace Notification.API.Consumers
{
    public class LessonCompletedConsumer : IConsumer<LessonCompletedEvent>
    {
        private readonly IMediator _mediator;
        private readonly ILogger<LessonCompletedConsumer> _logger;
        public LessonCompletedConsumer(IMediator mediator, ILogger<LessonCompletedConsumer> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }
        public async Task Consume(ConsumeContext<LessonCompletedEvent> context)
        {
            _logger.LogInformation(
                "Lesson Completed Consumer: Consuming lesson completed with lesson progress ID {Id}",
                context.Message.Id
            );

            var request = context.Message;
            var command = new CreateNotificationCommand
            {
                Title = "Lesson Completed!",
                UserId = request.StudentId,
                Message = $"You've just completed the lesson **{request.LessonName}**! \n" +
                          $"Keep up the great work and continue your learning journey.",
                ClickUrl = $"/api/lessons/{request.LessonId}"
            };

            await _mediator.Send(command);
        }
    }
}
