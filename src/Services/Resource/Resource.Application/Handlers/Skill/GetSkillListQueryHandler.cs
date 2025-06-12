using MediatR;
using Microsoft.EntityFrameworkCore;
using Resource.Application.Common.Interfaces;
using Resource.Application.Queries.Skill;

namespace Resource.Application.Handlers.Skill
{
    public class GetSkillListQueryHandler : IRequestHandler<GetSkillListQuery, List<Shared.Protos.Resource.Skill>>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public GetSkillListQueryHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<Shared.Protos.Resource.Skill>> Handle(GetSkillListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var skills = await _unitOfWork.Skills.GetAllAsync(cancellationToken: cancellationToken);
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
