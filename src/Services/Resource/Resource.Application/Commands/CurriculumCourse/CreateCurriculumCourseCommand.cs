using FluentValidation;
using MediatR;

namespace Resource.Application.Commands.CurriculumCourse
{
    public class CreateCurriculumCourseCommand : IRequest
    {
        public int CurriculumId { get; set; }
        public int CourseId { get; set; }
    }

    public class DeleteCurriculumCourseCommandValidator : AbstractValidator<CreateCurriculumCourseCommand>
    {
        public DeleteCurriculumCourseCommandValidator()
        {
            RuleFor(x => x.CourseId).GreaterThan(0).WithMessage("Course ID must be greater than 0.");
            RuleFor(x => x.CurriculumId).GreaterThan(0).WithMessage("Curriculum ID must be greater than 0.");
        }
    }
}
