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
                .WithMessage("Image size must not exceed 5 MB.")
                .Must(BeAValidImage).WithMessage("Invalid image file format.");

            RuleFor(x => x.KitId)
                .GreaterThan(0)
                .WithMessage("KitId must be greater than 0.")
                .NotEmpty()
                .WithMessage("KitId is required.");
        }

        private bool BeAValidImage(byte[]? bytes)
        {
            if (bytes == null || bytes.Length < 4) return false;

            // JPEG magic number: FF D8 FF
            if (bytes[0] == 0xFF && bytes[1] == 0xD8 && bytes[2] == 0xFF)
                return true;

            // PNG magic number: 89 50 4E 47
            if (bytes[0] == 0x89 && bytes[1] == 0x50 && bytes[2] == 0x4E && bytes[3] == 0x47)
                return true;

            // GIF magic number: GIF87a or GIF89a
            if (bytes[0] == 0x47 && bytes[1] == 0x49 && bytes[2] == 0x46)
                return true;

            return false; // not recognized
        }
    }
}
