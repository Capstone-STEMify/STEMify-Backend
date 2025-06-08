using Contracts.Common.Interfaces;
using MediatR;
using Resource.Application.Commands.Skill;
using Resource.Infrastructure.Persistence;

namespace Resource.Application.Handlers.Skill
{
    public class CreateSkillCommandHandler : IRequestHandler<CreateSkillCommand, Shared.Protos.Resource.Skill>
    {
        private readonly IRepositoryBaseAsync<Domain.Entities.Skill, int, ResourceDbContext> _repo;

        public CreateSkillCommandHandler(IRepositoryBaseAsync<Domain.Entities.Skill, int, ResourceDbContext> repo)
        {
            _repo = repo;
        }

        public async Task<Shared.Protos.Resource.Skill> Handle(CreateSkillCommand request, CancellationToken cancellationToken)
        {
            try
            {

                var skill = new Domain.Entities.Skill
                {
                    SkillName = request.SkillName,
                    IconUrl = request.IconUrl,
                    Description = request.Description,
                };

                await _repo.CreateAsync(skill);
                await _repo.SaveChangesAsync();

                return new Shared.Protos.Resource.Skill()
                {
                    Id = skill.Id,
                    SkillName = skill.SkillName,
                    IconUrl = skill.IconUrl,
                    Description = skill.Description
                };
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"An error occurred while creating the Skill: {ex.Message}", ex);
            }
        }
    }
}
