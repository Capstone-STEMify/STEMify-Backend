using MediatR;

namespace Product.Application.Features.Component.Commands
{
    public record ConfirmReservationCommand(int OrderId) : IRequest;
}
