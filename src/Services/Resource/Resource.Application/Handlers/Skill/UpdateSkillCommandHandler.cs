using MediatR;
using Resource.Application.Commands.Skill;
using Resource.Application.Common.Interfaces;

namespace Resource.Application.Handlers.Skill
{
    public class UpdateSkillCommandHandler : IRequestHandler<UpdateSkillCommand, Shared.Protos.Resource.Skill>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public UpdateSkillCommandHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Shared.Protos.Resource.Skill> Handle(UpdateSkillCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var skill = await _unitOfWork.Skills.FindByIdAsync(request.Id, cancellationToken);
                if (skill == null) return null;

                skill.SkillName = request.SkillName;
                skill.Description = request.Description;
                skill.IconUrl = request.IconUrl;

                await _unitOfWork.Skills.UpdateAsync(skill, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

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
