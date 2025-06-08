using Contracts.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Resource.Application.Queries.Skill;
using Resource.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resource.Application.Handlers.Skill
{
    public class GetSkillListQueryHandler : IRequestHandler<GetSkillListQuery, List<Shared.Protos.Resource.Skill>>
    {
        private readonly IRepositoryBaseAsync<Domain.Entities.Skill, int, ResourceDbContext> _repo;

        public GetSkillListQueryHandler(IRepositoryBaseAsync<Domain.Entities.Skill, int, ResourceDbContext> repo)
        {
            _repo = repo;
        }

        public async Task<List<Shared.Protos.Resource.Skill>> Handle(GetSkillListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var skills = await _repo.FindAll().ToListAsync(cancellationToken);
                return skills.Select(Skill => new Shared.Protos.Resource.Skill
                {
                    Id = Skill.Id,
                    SkillName = Skill.SkillName,
                    Description = Skill.Description,
                    IconUrl = Skill.IconUrl,
                }).ToList();
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"An error occurred while retrieving the Skill list: {ex.Message}", ex);
            }
        }
    }
}
