using Contracts.Common.Interfaces;
using MediatR;
using Resource.Application.Queries.Skill;
using Resource.Infrastructure.Persistence;

namespace Resource.Application.Handlers.Skill
{
    public class GetSkillByIdQueryHandler : IRequestHandler<GetSkillByIdQuery, Shared.Protos.Resource.Skill>
    {
        private readonly IRepositoryBaseAsync<Domain.Entities.Skill, int, ResourceDbContext> _repo;

        public GetSkillByIdQueryHandler(IRepositoryBaseAsync<Domain.Entities.Skill, int, ResourceDbContext> repo)
        {
            _repo = repo;
        }

        public async Task<Shared.Protos.Resource.Skill> Handle(GetSkillByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var skill = await _repo.GetByIdAsync(request.Id);
                if (skill == null)
                    throw new KeyNotFoundException($"Skill with ID {request.Id} not found.");

                return new Shared.Protos.Resource.Skill()
                {
                    Id = skill.Id,
                    SkillName = skill.SkillName,
                    Description = skill.Description,
                    IconUrl = skill.IconUrl,
                };
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"An error occurred while retrieving the Skill: {ex.Message}", ex);
            }
        }
    }
}
