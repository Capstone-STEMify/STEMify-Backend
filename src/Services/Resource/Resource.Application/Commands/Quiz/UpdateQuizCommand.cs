using FluentValidation;
using MediatR;
using Shared.Protos.Resource;

namespace Resource.Application.Commands.Quiz
{
    public class UpdateQuizCommand : IRequest<QuizResponse>
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public double TotalMarks { get; set; }
        public double PassingMarks { get; set; }
        public int Duration { get; set; }
        public QuizStatus Status { get; set; }
    }

    public class UpdateQuizCommandValidator : AbstractValidator<UpdateQuizCommand>
    {
        public UpdateQuizCommandValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Quiz ID must be greater than 0.");

            RuleFor(x => x.Title)
                .NotEmpty()
                .WithMessage("Title is required.")
                .MaximumLength(255)
                .WithMessage("Title must not exceed 255 characters.");

            RuleFor(x => x.Duration)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Duration must be 0 or greater.");

            RuleFor(x => x.Status).IsInEnum().WithMessage("Status must be a valid enum value.");

            RuleFor(x => x.TotalMarks)
                .GreaterThan(0)
                .WithMessage("TotalMarks must be greater than 0.");

            RuleFor(x => x.PassingMarks)
                .GreaterThanOrEqualTo(0)
                .WithMessage("PassingMarks must be greater than or equal to 0.")
                .LessThanOrEqualTo(x => x.TotalMarks)
                .WithMessage("PassingMarks must not exceed TotalMarks.");

            RuleFor(x => x)
                .Must(x => x.PassingMarks <= x.TotalMarks)
                .WithMessage("PassingMarks must not exceed TotalMarks.");
        }
    }
}
