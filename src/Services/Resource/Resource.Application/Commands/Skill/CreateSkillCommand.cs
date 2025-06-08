using MediatR;
using Shared.Protos.Resource;

namespace Resource.Application.Commands.Skill
{
    public class CreateSkillCommand : IRequest<Shared.Protos.Resource.Skill>
    {
        public string SkillName { get; set; }
        public string IconUrl { get; set; }
        public string Description { get; set; }
    }
}
