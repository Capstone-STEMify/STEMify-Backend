using MediatR;
using Resource.Application.Commands.Section;
using Resource.Application.Common.Interfaces;

namespace Resource.Application.Handlers.Section
{
    public class DeleteSectionCommandHandler : IRequestHandler<DeleteSectionCommand>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public DeleteSectionCommandHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(DeleteSectionCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var section = await _unitOfWork.Sections.FindByIdAsync(
                    request.Id,
                    cancellationToken
                );
                if (section == null)
                    throw new KeyNotFoundException($"Section with ID {request.Id} not found.");

                await _unitOfWork.Sections.DeleteAsync(section, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while deleting the section: {ex.Message}",
                    ex
                );
            }
        }
    }
}
