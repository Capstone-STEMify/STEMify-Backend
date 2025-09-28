using MediatR;
using Resource.Application.Commands.Component;
using Resource.Application.Common.Interfaces;

namespace Resource.Application.Handlers.Component
{
    public class DeleteComponentCommandHandler : IRequestHandler<DeleteComponentCommand>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public DeleteComponentCommandHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(DeleteComponentCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var component = await _unitOfWork.Components.FindByIdAsync(
                    request.Id,
                    cancellationToken
                );
                if (component == null)
                    throw new KeyNotFoundException($"Component with ID {request.Id} not found.");

                await _unitOfWork.Components.DeleteAsync(component, cancellationToken);

                var kit = await _unitOfWork.Kits.FindByIdAsync(
                    component.KitId,
                    cancellationToken
                );
                if (kit != null)
                {
                    kit.TotalComponents = Math.Max(0, kit.TotalComponents - 1);
                    await _unitOfWork.Kits.UpdateAsync(kit, cancellationToken);
                }

                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while deleting the Component: {ex.Message}",
                    ex
                );
            }
        }
    }
}
