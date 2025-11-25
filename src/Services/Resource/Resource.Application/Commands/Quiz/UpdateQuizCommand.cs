using MediatR;
using Shared.Protos.Resource;

namespace Resource.Application.Commands.Quiz
{
    public class UpdateQuizCommand : IRequest<QuizResponse>
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public double? TotalMarks { get; set; }
        public double? PassingMarks { get; set; }
        public int? DurationDays { get; set; }
        public int? TimeLimitMinutes { get; set; }
        public int? CooldownHours { get; set; }
        public Domain.Enums.ContentStatus? Status { get; set; }
    }
}
