using MediatR;

namespace Resource.Application.Commands.Agent
{
    public class SummaryLessonCommand : IRequest<string>
    {
        public int LessonId { get; set; }
    }
}
