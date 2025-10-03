using MediatR;
using Shared.Protos.Product;

namespace Product.Application.Features.KitComponents.Commands
{
    public class UpdateKitComponentCommand : IRequest<KitComponentResponse>
    {
        public int Id { get; set; }
        public int? Quantity { get; set; }
        public bool? IsMainComponent { get; set; } 
    }
}
