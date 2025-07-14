using EventBus.Messages;
using MassTransit;
using MediatR;
using Notification.Application.Commands;
using Notification.Application.Common.Interfaces.Services;
using Notification.Infrastructure.Helpers;

namespace Notification.API.Consumers
{
    public class LessonCompletedConsumer : IConsumer<LessonCompletedEvent>
    {
        private readonly IMediator _mediator;
        private readonly ILogger<LessonCompletedConsumer> _logger;
        private readonly IEmailService _emailService;

        public LessonCompletedConsumer(
            IMediator mediator,
            ILogger<LessonCompletedConsumer> logger,
            IEmailService emailService
        )
        {
            _mediator = mediator;
            _logger = logger;
            _emailService = emailService;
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
                Message =
                    $"You've just completed the lesson **{request.LessonName}**! \n"
                    + $"Keep up the great work and continue your learning journey.",
                ClickUrl = $"/api/lessons/{request.LessonId}",
            };

            await _mediator.Send(command);

            // Send email
            if (!string.IsNullOrEmpty(request.StudentEmail))
            {
                // Subject
                var subject = EmailTemplateHelper.GetCompletionSubject(request.LessonName);

                // HtmlBody
                var htmlBody = EmailTemplateHelper.GetCompletionHtmlBody(
                    request.StudentName,
                    request.LessonName
                );

                try
                {
                    await _emailService.SendEmailAsync(request.StudentEmail, subject, htmlBody);
                    _logger.LogInformation(
                        "LessonCompletedConsumer: Sent congratulation email to {Email}",
                        request.StudentEmail
                    );
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "LessonCompletedConsumer: Failed to send email to {Email}",
                        request.StudentEmail
                    );
                }
            }
        }
    }
}
