using FluentValidation;
using MediatR;
using Resource.Domain.Enums;
using Shared.Protos.Resource;

namespace Resource.Application.Commands.Assignment
{
    public class CreateAssignmentCommand : IRequest<GrpcAssignmentModel>
    {
        public int SectionId { get; set; }
        public decimal PassingScore { get; set; } = 80;
        public int? DurationDays { get; set; }
        public List<CreateAssignmentQuestionModel> AssignmentQuestions { get; set; } = [];
    }

    public class CreateAssignmentQuestionModel
    {
        public AssignmentQuestionType AssignmentQuestionType { get; set; }
        public string Content { get; set; } = string.Empty;
        public int OrderIndex { get; set; }
        public decimal Points { get; set; }
    }

    public class CreateAssignmentCommandValidator : AbstractValidator<CreateAssignmentCommand>
    {
        public CreateAssignmentCommandValidator()
        {
            RuleFor(x => x.SectionId)
                .GreaterThan(0)
                .WithMessage("SectionId must be greater than 0.");

            RuleForEach(x => x.AssignmentQuestions)
                .SetValidator(new CreateAssignmentQuestModelValidator());

            RuleFor(x => x.AssignmentQuestions)
                .NotEmpty()
                .WithMessage("At least one question must be provided.");
        }
    }

    public class CreateAssignmentQuestModelValidator : AbstractValidator<CreateAssignmentQuestionModel>
    {
        public CreateAssignmentQuestModelValidator()
        {
            RuleFor(x => x.AssignmentQuestionType)
                .IsInEnum()
                .WithMessage("AssignmentType must be a valid enum value.");

            RuleFor(x => x.Content)
                .NotEmpty()
                .WithMessage("Content is required.");

            RuleFor(x => x.OrderIndex)
                .GreaterThanOrEqualTo(0)
                .WithMessage("OrderIndex must be 0 or greater.");

            RuleFor(x => x.Points)
                .GreaterThan(0)
                .WithMessage("Points must be greater than 0.");
        }
    }
}
