using FluentValidation;

namespace Resource.Application.Models.KitImage
{
    public class KitImageUploadDto
    {
        public byte[] ImageBytes { get; set; }
        public string AltText { get; set; }
    }

    public class KitImageUploadDtoValidator : AbstractValidator<KitImageUploadDto>
    {
        public KitImageUploadDtoValidator()
        {
            RuleFor(x => x.ImageBytes)
                .NotEmpty().WithMessage("Image is required.")
                .Must(BeAValidImage).WithMessage("Invalid image file format.");

            RuleFor(x => x.AltText)
                .NotEmpty().WithMessage("Alt text is required.")
                .MaximumLength(255);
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
