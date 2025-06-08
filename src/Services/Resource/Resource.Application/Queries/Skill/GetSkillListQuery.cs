using MediatR;

namespace Resource.Application.Queries.Skill
{
    public class GetSkillListQuery : IRequest<List<Shared.Protos.Resource.Skill>>
    {
    }
}
