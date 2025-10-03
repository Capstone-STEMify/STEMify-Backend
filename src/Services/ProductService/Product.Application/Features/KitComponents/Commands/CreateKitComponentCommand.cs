using MediatR;
using Shared.Protos.Product;

namespace Product.Application.Features.KitComponents.Commands
{
    public class CreateKitComponentCommand : IRequest<KitComponentResponse>
    {
        public int KitId { get; set; }
        public int ComponentId { get; set; }
        public int Quantity { get; set; }
        public bool IsMainComponent { get; set; } = false;
    }
}
