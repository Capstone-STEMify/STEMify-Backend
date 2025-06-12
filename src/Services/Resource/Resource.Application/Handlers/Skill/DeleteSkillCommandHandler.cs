using Contracts.Abstractions.Persistence;
using MediatR;
using Resource.Application.Commands.Skill;
using Resource.Infrastructure.Persistence;

namespace Resource.Application.Handlers.Skill
{
    public class DeleteSkillCommandHandler : IRequestHandler<DeleteSkillCommand>
    {
        private readonly IUnitOfWork<ResourceDbContext> _unitOfWork;

        public DeleteSkillCommandHandler(IUnitOfWork<ResourceDbContext> unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(DeleteSkillCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var skill = await _unitOfWork.Repository<Domain.Entities.Skill, int>().GetByIdAsync(request.Id);
                if (skill == null)
                    throw new KeyNotFoundException($"Skill with ID {request.Id} not found.");

                await _unitOfWork.Repository<Domain.Entities.Skill, int>().DeleteAsync(skill);
                await _unitOfWork.CommitAsync();
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"An error occurred while deleting the Skill: {ex.Message}", ex);
            }
        }
    }
}
