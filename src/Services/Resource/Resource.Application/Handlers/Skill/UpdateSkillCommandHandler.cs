using Contracts.Common.Interfaces;
using MediatR;
using Resource.Application.Commands.Skill;
using Resource.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resource.Application.Handlers.Skill
{
    public class UpdateSkillCommandHandler : IRequestHandler<UpdateSkillCommand, Shared.Protos.Resource.Skill>
    {
        private readonly IRepositoryBaseAsync<Domain.Entities.Skill, int, ResourceDbContext> _repo;

        public UpdateSkillCommandHandler(IRepositoryBaseAsync<Domain.Entities.Skill, int, ResourceDbContext> repo)
        {
            _repo = repo;
        }

        public async Task<Shared.Protos.Resource.Skill> Handle(UpdateSkillCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var skill = await _repo.GetByIdAsync(request.Id);
                if (skill == null) return null;

                skill.SkillName = request.SkillName;
                skill.Description = request.Description;
                skill.IconUrl = request.IconUrl;

                await _repo.UpdateAsync(skill);
                await _repo.SaveChangesAsync();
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
                throw new ApplicationException($"An error occurred while updating the Skill: {ex.Message}", ex);
            }
        }
    }
}
