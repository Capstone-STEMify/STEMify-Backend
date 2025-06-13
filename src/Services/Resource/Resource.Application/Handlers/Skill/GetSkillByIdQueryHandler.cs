using MediatR;
using Resource.Application.Common.Interfaces;
using Resource.Application.Queries.Skill;

namespace Resource.Application.Handlers.Skill
{
    public class GetSkillByIdQueryHandler : IRequestHandler<GetSkillByIdQuery, Shared.Protos.Resource.Skill>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public GetSkillByIdQueryHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Shared.Protos.Resource.Skill> Handle(GetSkillByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var skill = await _unitOfWork.Skills.FindByIdAsync(request.Id, cancellationToken);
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
