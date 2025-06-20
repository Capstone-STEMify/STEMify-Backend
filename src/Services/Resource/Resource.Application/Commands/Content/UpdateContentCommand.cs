using FluentValidation;
using MediatR;
using Shared.Protos.Resource;

namespace Resource.Application.Commands.Content
{
    public class UpdateContentCommand : IRequest<ContentResponse>
    {
        public int Id { get; set; }
        public ContentType ContentType { get; set; }
        public string ContentName { get; set; }
        public string FileName { get; set; }
        public string FileUrl { get; set; }
        public ContentStatus Status { get; set; }
    }

    public class UpdateContentCommandValidator : AbstractValidator<UpdateContentCommand>
    {
        public UpdateContentCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Content ID must be greater than 0.");

            RuleFor(x => x.ContentType)
                .IsInEnum().WithMessage("ContentType must be a valid enum value.");

            RuleFor(x => x.ContentName)
                .NotEmpty().WithMessage("ContentName is required.");

            RuleFor(x => x.Status)
                .IsInEnum().WithMessage("Status must be a valid enum value.");
        }
    }
}
