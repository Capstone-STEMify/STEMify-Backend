using MediatR;
using Shared.Protos.Product;

namespace Product.Application.Features.InventoryReservation.Commands
{
    public record ReserveInventoryItemDto(int ProductId, int Quantity);

    public record ReserveInventoryCommand(
        int OrderId,
        List<ReserveInventoryItemDto> Items,
        int TtlSeconds
    ) : IRequest<ReserveInventoryResponse>;
}
