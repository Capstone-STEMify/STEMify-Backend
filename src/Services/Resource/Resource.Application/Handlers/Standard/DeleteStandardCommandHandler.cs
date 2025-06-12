using Contracts.Abstractions.Persistence;
using MediatR;
using Resource.Application.Commands.Standard;
using Resource.Infrastructure.Persistence;

namespace Resource.Application.Handlers.Standard
{
    public class DeleteStandardCommandHandler : IRequestHandler<DeleteStandardCommand>
    {
        private readonly IUnitOfWork<ResourceDbContext> _unitOfWork;

        public DeleteStandardCommandHandler(IUnitOfWork<ResourceDbContext> unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(DeleteStandardCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var standard = await _unitOfWork.Repository<Domain.Entities.Standard, int>().GetByIdAsync(request.Id);
                if (standard == null)
                    throw new KeyNotFoundException($"Standard with ID {request.Id} not found.");

                await _unitOfWork.Repository<Domain.Entities.Standard, int>().DeleteAsync(standard);
                await _unitOfWork.CommitAsync();
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"An error occurred while deleting the Standard: {ex.Message}", ex);
            }
        }
    }
}
