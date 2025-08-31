using FluentValidation;
using MediatR;
using Shared.Protos.Resource;

namespace Resource.Application.Commands.KitImage
{
    public class UpdateKitImageCommand : IRequest<KitImageResponse>
    {
        public int Id { get; set; }
        public byte[]? ImageBytes { get; set; }
        public string? AltText { get; set; }
    }

    public class UpdateKitImageCommandValidator : AbstractValidator<UpdateKitImageCommand>
    {
        public UpdateKitImageCommandValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("KitImage ID must be greater than 0.");

            RuleFor(x => x.ImageBytes)
                .Must(bytes => bytes == null || bytes.Length <= 5 * 1024 * 1024)
                .WithMessage("Image size must not exceed 5 MB.");
        }
    }
}
