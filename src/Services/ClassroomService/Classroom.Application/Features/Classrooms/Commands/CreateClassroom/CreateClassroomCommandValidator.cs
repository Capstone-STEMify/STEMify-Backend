using FluentValidation;

namespace Classroom.Application.Features.Classrooms.Commands.CreateClassroom
{
    public class CreateClassroomCommandValidator : AbstractValidator<CreateClassroomCommand>
    {
        public CreateClassroomCommandValidator()
        {
            RuleFor(p => p.CreateClassroomModel.Name)
                .NotEmpty().WithMessage("Classroom name is required.")
                .NotNull()
                .MaximumLength(255).WithMessage("Classroom name must not exceed 255 characters.");

            RuleFor(x => x.CreateClassroomModel.Grade)
            .NotEmpty().WithMessage("Grade is required.")
            .MaximumLength(50).WithMessage("Grade must not exceed 50 characters.");

            RuleFor(x => x.CreateClassroomModel.Description)
            .MaximumLength(1000).WithMessage("Description must not exceed 1000 characters.");

            RuleFor(x => x.CreateClassroomModel.TeacherId)
            .NotEmpty().WithMessage("Teacher ID is required.");

            RuleFor(x => x.CreateClassroomModel.StartDate)
            .NotEmpty().WithMessage("Start date is required.")
            .Must(date => date.ToDateTime(TimeOnly.MinValue) > DateTime.Now)
            .WithMessage("Start date must be in the future.");

            RuleFor(x => x.CreateClassroomModel.EndDate)
            .NotEmpty().WithMessage("End date is required.");

            RuleFor(x => x.CreateClassroomModel)
            .Must(x => x.StartDate < x.EndDate)
            .WithMessage("Start date must be earlier than end date.");

        }
    }
}
