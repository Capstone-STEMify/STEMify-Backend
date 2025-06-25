using FluentValidation;
using MediatR;
using Shared.Protos.Resource;

namespace Resource.Application.Commands.Question
{
    public class UpdateQuestionCommand : IRequest<QuestionResponse>
    {
        public int Id { get; set; }
        public QuestionType QuestionType { get; set; }
        public string Content { get; set; }
        public int OrderIndex { get; set; }
    }

    public class UpdateQuestionCommandValidator : AbstractValidator<UpdateQuestionCommand>
    {
        public UpdateQuestionCommandValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Question ID must be greater than 0.");

            RuleFor(x => x.QuestionType)
                .IsInEnum()
                .WithMessage("QuestionType must be a valid enum value.");

            RuleFor(x => x.Content).NotEmpty().WithMessage("Content is required.");

            RuleFor(x => x.OrderIndex)
                .GreaterThanOrEqualTo(0)
                .WithMessage("OrderIndex must be 0 or greater.");
        }
    }
}
