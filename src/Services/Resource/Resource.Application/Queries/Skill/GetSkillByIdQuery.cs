using MediatR;
using Shared.Protos.Resource;

namespace Resource.Application.Queries.Skill
{
    public class GetSkillByIdQuery : IRequest<SkillResponse>
    {
        public int Id { get; set; }

        public GetSkillByIdQuery(int id)
        {
            Id = id;
        }
    }
}
