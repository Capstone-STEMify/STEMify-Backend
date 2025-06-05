using MediatR;
using Shared.Protos.Resource;

namespace Resource.Application.Commands.Skill
{
    public class UpdateSkillCommand : IRequest<Shared.Protos.Resource.Skill>
    {
        public int Id { get; set; }
        public string SkillName { get; set; }
        public string IconUrl { get; set; }
        public string Description { get; set; }
    }
}
