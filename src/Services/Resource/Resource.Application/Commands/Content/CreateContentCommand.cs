using FluentValidation;
using MediatR;
using Shared.Protos.Resource;

namespace Resource.Application.Commands.Content
{
    public class CreateContentCommand : IRequest<ContentResponse>
    {
        public ContentType ContentType { get; set; }
        public string ContentName { get; set; }
        public string FileName { get; set; }
        public string FileUrl { get; set; }
        public ContentStatus Status { get; set; }
        public int SectionId { get; set; }
    }

    public class CreateContentCommandValidator : AbstractValidator<CreateContentCommand>
    {
        public CreateContentCommandValidator()
        {
            RuleFor(x => x.Status).IsInEnum().WithMessage("Status must be a valid enum value.");

            RuleFor(x => x.ContentType)
                .IsInEnum()
                .WithMessage("ContentType must be a valid enum value.");

            RuleFor(x => x.ContentName).NotEmpty().WithMessage("ContentName is required.");

            RuleFor(x => x.SectionId)
                .GreaterThan(0)
                .WithMessage("SectionId must be greater than 0.")
                .WithMessage("SectionId is required.");
        }
    }
}
