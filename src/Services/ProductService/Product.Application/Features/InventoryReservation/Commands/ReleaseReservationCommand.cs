using MediatR;

namespace Product.Application.Features.Component.Commands
{
    public record ReleaseReservationCommand(int OrderId) : IRequest;
}
