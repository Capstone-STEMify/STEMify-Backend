using Classroom.Application.Models.ClassroomModels;
using FluentValidation;

namespace Classroom.Application.Features.Classrooms.Commands.CreateClassroom
{
    public class CreateClassroomModelValidator : AbstractValidator<CreateClassroomModel>
    {
        public CreateClassroomModelValidator()
        {
            RuleFor(p => p.Name)
                .NotEmpty().WithMessage("Classroom name is required.")
                .MaximumLength(255).WithMessage("Classroom name must not exceed 255 characters.");

            RuleFor(x => x.Grade)
            .NotEmpty().WithMessage("Grade is required.")
            .MaximumLength(50).WithMessage("Grade must not exceed 50 characters.");

            RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Description must not exceed 1000 characters.");

            RuleFor(x => x.TeacherId)
            .NotEmpty().WithMessage("Teacher ID is required.");

            RuleFor(x => x.StartDate)
            .NotEmpty().WithMessage("Start date is required.")
            .Must(date => date.ToDateTime(TimeOnly.MinValue) > DateTime.Now)
            .WithMessage("Start date must be in the future.");

            RuleFor(x => x.EndDate)
            .NotEmpty().WithMessage("End date is required.");

            RuleFor(x => x)
            .Must(x => x.StartDate < x.EndDate)
            .WithMessage("Start date must be earlier than end date.");

        }
    }

    public class CreateClassroomCommandValidator : AbstractValidator<CreateClassroomCommand>
    {
        public CreateClassroomCommandValidator()
        {
            RuleFor(x => x.CreateClassroomModel)
                .NotNull().WithMessage("Model is required.")
                .SetValidator(new CreateClassroomModelValidator());
        }
    }

}
