using FluentValidation;
using MediatR;
using Shared.Protos.Resource;

namespace Resource.Application.Commands.Course
{
    public class CreateCourseCommand : IRequest<CourseResponse>
    {
        public string Title { get; set; }
        public byte[] ImageBytes { get; set; }
        public string Slug { get; set; }
        public string Description { get; set; }
        public int NumberOfSection { get; set; }
        public int Duration { get; set; }
        public CourseStatus Status { get; set; }
        public bool IsPublic { get; set; }
        public string CreatedByUserId { get; set; }
        public int AgeRangeId { get; set; }
        public List<int> SkillIds { get; set; } = new List<int>();
        public List<int> CategoryIds { get; set; } = new List<int>();
        public List<int> StandardIds { get; set; } = new List<int>();
    }

    public class CreateCourseCommandValidator : AbstractValidator<CreateCourseCommand>
    {
        public CreateCourseCommandValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty()
                .WithMessage("Title is required.")
                .MaximumLength(255)
                .WithMessage("Title must not exceed 255 characters.");

            RuleFor(x => x.Slug)
                .NotEmpty()
                .WithMessage("Slug is required.")
                .Matches("^[a-z0-9]+(?:-[a-z0-9]+)*$")
                .WithMessage("Slug must be lowercase and hyphen-separated.");

            RuleFor(x => x.ImageBytes)
                .Must(bytes => bytes == null || bytes.Length <= 5 * 1024 * 1024)
                .WithMessage("Image size must not exceed 5 MB.");

            RuleFor(x => x.Description).NotEmpty().WithMessage("Description is required.");

            RuleFor(x => x.NumberOfSection)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Number of sections must be 0 or greater.");

            RuleFor(x => x.Duration)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Duration must be 0 or greater.");

            RuleFor(x => x.Status).IsInEnum().WithMessage("Status must be a valid enum value.");

            RuleFor(x => x.CreatedByUserId).NotEmpty().WithMessage("CreatedByUserId is required.");
        }
    }
}
