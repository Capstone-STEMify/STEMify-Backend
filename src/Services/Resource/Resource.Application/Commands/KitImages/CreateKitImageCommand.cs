using FluentValidation;
using MediatR;
using Shared.Protos.Resource;

namespace Resource.Application.Commands.KitImage
{
    public class CreateKitImageCommand : IRequest<KitImageResponse>
    {
        public int KitId { get; set; }
        public byte[] ImageBytes { get; set; }
        public string AltText { get; set; }
    }

    public class CreateKitImageCommandValidator : AbstractValidator<CreateKitImageCommand>
    {
        public CreateKitImageCommandValidator()
        {
            RuleFor(x => x.AltText)
                .NotEmpty()
                .WithMessage("AltText is required.")
                .MaximumLength(255)
                .WithMessage("AltText must not exceed 255 characters.");

            RuleFor(x => x.ImageBytes)
                .Must(bytes => bytes == null || bytes.Length <= 5 * 1024 * 1024)
                .WithMessage("Image size must not exceed 5 MB.");

            RuleFor(x => x.KitId)
                .GreaterThan(0)
                .WithMessage("KitId must be greater than 0.")
                .NotEmpty()
                .WithMessage("KitId is required.");
        }
    }
}
