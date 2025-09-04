using FluentValidation;
using MediatR;

namespace Resource.Application.Commands.CurriculumCourse
{
    public class CreateCurriculumCourseCommand : IRequest
    {
        public int CurriculumId { get; set; }
        public List<int> CourseIds { get; set; } = [];
    }

    public class DeleteCurriculumCourseCommandValidator : AbstractValidator<CreateCurriculumCourseCommand>
    {
        public DeleteCurriculumCourseCommandValidator()
        {
            RuleFor(x => x.CurriculumId).GreaterThan(0).WithMessage("Curriculum ID must be greater than 0.");
        }
    }
}
