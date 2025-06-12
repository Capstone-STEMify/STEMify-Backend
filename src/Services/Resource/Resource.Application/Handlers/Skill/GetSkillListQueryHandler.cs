using Contracts.Abstractions.Persistence;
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
        private readonly IUnitOfWork<ResourceDbContext> _unitOfWork;

        public GetSkillListQueryHandler(IUnitOfWork<ResourceDbContext> unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<Shared.Protos.Resource.Skill>> Handle(GetSkillListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var skills = await _unitOfWork.Repository<Domain.Entities.Skill, int>()
                    .FindAll()
                    .ToListAsync(cancellationToken);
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
