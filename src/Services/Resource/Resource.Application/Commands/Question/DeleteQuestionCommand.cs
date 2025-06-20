using FluentValidation;
using MediatR;

namespace Resource.Application.Commands.Question
{
    public class DeleteQuestionCommand : IRequest
    {
        public int Id { get; set; }
    }
    public class DeleteQuestionCommandValidator : AbstractValidator<DeleteQuestionCommand>
    {
        public DeleteQuestionCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Question ID must be greater than 0.");
        }
    }
}
