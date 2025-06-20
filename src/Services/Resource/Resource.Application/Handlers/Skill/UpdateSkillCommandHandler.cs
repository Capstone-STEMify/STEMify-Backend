using MediatR;
using Resource.Application.Commands.Skill;
using Resource.Application.Common.Interfaces;
using Resource.Application.Specifications.Skills;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Skill
{
    public class UpdateSkillCommandHandler : IRequestHandler<UpdateSkillCommand, SkillResponse>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public UpdateSkillCommandHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<SkillResponse> Handle(
            UpdateSkillCommand request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var spec = new SkillByIdSpecification(request.Id);
                var skill = await _unitOfWork.Skills.FirstOrDefaultAsync(spec, cancellationToken);
                if (skill == null)
                    return null;

                skill.SkillName = request.SkillName;
                skill.Description = request.Description;
                skill.IconUrl = request.IconUrl;

                await _unitOfWork.Skills.UpdateAsync(skill, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                var response = new SkillResponse()
                {
                    Id = skill.Id,
                    SkillName = skill.SkillName,
                    Description = skill.Description,
                    IconUrl = skill.IconUrl,
                };

                response.CourseIds.AddRange(
                    skill.CourseSkills?.Select(x => x.CourseId.ToString())
                        ?? Enumerable.Empty<string>()
                );

                return response;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while updating the Skill: {ex.Message}",
                    ex
                );
            }
        }
    }
}
