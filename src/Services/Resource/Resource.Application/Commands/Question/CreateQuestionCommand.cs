using FluentValidation;
using MediatR;
using Shared.Protos.Resource;

namespace Resource.Application.Commands.Question
{
    public class CreateQuestionCommand : IRequest<QuestionResponse>
    {
        public QuestionType QuestionType { get; set; }
        public string Content { get; set; }
        public int OrderIndex { get; set; }
        public int QuizId { get; set; }
    }

    public class CreateQuestionCommandValidator : AbstractValidator<CreateQuestionCommand>
    {
        public CreateQuestionCommandValidator()
        {
            RuleFor(x => x.QuestionType)
                .IsInEnum().WithMessage("QuestionType must be a valid enum value.");

            RuleFor(x => x.Content)
                .NotEmpty().WithMessage("Content is required.");

            RuleFor(x => x.QuizId)
                .GreaterThan(0).WithMessage("QuizId must be greater than 0.");

            RuleFor(x => x.OrderIndex)
                .GreaterThanOrEqualTo(0).WithMessage("OrderIndex must be 0 or greater.");
        }
    }
}
