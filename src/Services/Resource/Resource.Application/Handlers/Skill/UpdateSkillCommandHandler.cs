using Contracts.Abstractions.Persistence;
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
        private readonly IUnitOfWork<ResourceDbContext> _unitOfWork;

        public UpdateSkillCommandHandler(IUnitOfWork<ResourceDbContext> unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Shared.Protos.Resource.Skill> Handle(UpdateSkillCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var skill = await _unitOfWork.Repository<Domain.Entities.Skill, int>().GetByIdAsync(request.Id);
                if (skill == null) return null;

                skill.SkillName = request.SkillName;
                skill.Description = request.Description;
                skill.IconUrl = request.IconUrl;

                await _unitOfWork.Repository<Domain.Entities.Skill, int>().UpdateAsync(skill);
                await _unitOfWork.CommitAsync();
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
