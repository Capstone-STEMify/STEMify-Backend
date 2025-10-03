using MediatR;

namespace Product.Application.Features.KitComponents.Commands
{
    public class DeleteKitComponentCommand : IRequest<bool>
    {
        public int Id { get; set; }
    }
}
