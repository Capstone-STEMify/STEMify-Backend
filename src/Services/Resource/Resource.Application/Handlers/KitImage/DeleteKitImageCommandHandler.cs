using MediatR;
using Resource.Application.Commands.KitImage;
using Resource.Application.Common.Interfaces;

namespace Resource.Application.Handlers.KitImage
{
    public class DeleteKitImageCommandHandler : IRequestHandler<DeleteKitImageCommand>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public DeleteKitImageCommandHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(DeleteKitImageCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var kit = await _unitOfWork.KitImages.FindByIdAsync(
                    request.Id,
                    cancellationToken
                );
                if (kit == null)
                    throw new KeyNotFoundException($"KitImage with ID {request.Id} not found.");

                await _unitOfWork.KitImages.DeleteAsync(kit, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while deleting the KitImage: {ex.Message}",
                    ex
                );
            }
        }
    }
}
