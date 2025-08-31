using MediatR;
using Resource.Application.Commands.Kit;
using Resource.Application.Common.Interfaces;

namespace Resource.Application.Handlers.Kit
{
    public class DeleteKitCommandHandler : IRequestHandler<DeleteKitCommand>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public DeleteKitCommandHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(DeleteKitCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var kit = await _unitOfWork.Kits.FindByIdAsync(
                    request.Id,
                    cancellationToken
                );
                if (kit == null)
                    throw new KeyNotFoundException($"Kit with ID {request.Id} not found.");

                await _unitOfWork.Kits.DeleteAsync(kit, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while deleting the Kit: {ex.Message}",
                    ex
                );
            }
        }
    }
}
