using Contracts.Common.Interfaces;
using MediatR;
using Resource.Application.Commands.Skill;
using Resource.Infrastructure.Persistence;

namespace Resource.Application.Handlers.Skill
{
    public class DeleteSkillCommandHandler : IRequestHandler<DeleteSkillCommand>
    {
        private readonly IRepositoryBaseAsync<Domain.Entities.Skill, int, ResourceDbContext> _repo;

        public DeleteSkillCommandHandler(IRepositoryBaseAsync<Domain.Entities.Skill, int, ResourceDbContext> repo)
        {
            _repo = repo;
        }

        public async Task Handle(DeleteSkillCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var skill = await _repo.GetByIdAsync(request.Id);
                if (skill == null)
                    throw new KeyNotFoundException($"Skill with ID {request.Id} not found.");

                await _repo.DeleteAsync(skill);
                await _repo.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"An error occurred while deleting the Skill: {ex.Message}", ex);
            }
        }
    }
}
