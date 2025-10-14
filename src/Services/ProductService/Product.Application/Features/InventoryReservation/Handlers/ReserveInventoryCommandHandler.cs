using MediatR;
using Product.Application.Common.Interfaces;
using Product.Application.Features.InventoryReservation.Commands;
using Product.Application.Specifications;
using Product.Domain.Entities;
using Shared.Protos.Product;

namespace Product.Application.Features.Component.Handlers
{
    public class ReserveInventoryCommandHandler
    : IRequestHandler<ReserveInventoryCommand, ReserveInventoryResponse>
    {
        private readonly IProductUnitOfWork _unitOfWork;

        public ReserveInventoryCommandHandler(IProductUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ReserveInventoryResponse> Handle(
            ReserveInventoryCommand request,
            CancellationToken cancellationToken
        )
        {
            var spec = new InventoryReservationByOrderIdSpecification(request.OrderId);

            var existingReservation = await _unitOfWork.InventoryReservations
                .FirstOrDefaultAsync(spec, cancellationToken);

            if (existingReservation != null)
            {
                return new ReserveInventoryResponse
                {
                    Reserved = true,
                    Message = "Inventory already reserved for this order.",
                    ReservationId = existingReservation.Id
                };
            }

            foreach (var item in request.Items)
            {
                var product = await _unitOfWork.Products.FindByIdAsync(item.ProductId, cancellationToken);

                if (product == null || (product is KitProduct kit && kit.StockQuantity < item.Quantity))
                {
                    return new ReserveInventoryResponse
                    {
                        Reserved = false,
                        Message = $"Product with ID {item.ProductId} not found or insufficient stock.",
                    };
                }
            }

            // Create reservations
            var reservations = request.Items.Select(item => new Domain.Entities.InventoryReservation
            {
                OrderId = request.OrderId,
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                ExpiresAt = DateTimeOffset.UtcNow.AddSeconds(request.TtlSeconds).UtcDateTime
            }).ToList();

            await _unitOfWork.InventoryReservations.AddRangeAsync(reservations, cancellationToken);

            // Optionally reduce stock (pending)
            foreach (var item in request.Items)
            {
                var product = await _unitOfWork.Products.FindByIdAsync(item.ProductId, cancellationToken);
                if (product != null)
                    if (product is KitProduct kit)
                        kit.StockQuantity -= item.Quantity;
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new ReserveInventoryResponse
            {
                Reserved = true,
                Message = "Inventory reserved successfully.",
                ReservationId = reservations.First().Id
            };
        }
    }
}
