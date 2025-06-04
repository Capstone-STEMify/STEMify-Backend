using MediatR;

namespace Resource.Application.Commands.Skill
{
    public class DeleteSkillCommand : IRequest
    {
        public int Id { get; set; }
    }
}
