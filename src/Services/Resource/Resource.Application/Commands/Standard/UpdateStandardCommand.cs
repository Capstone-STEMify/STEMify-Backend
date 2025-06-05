using MediatR;
using Shared.Protos.Resource;

namespace Resource.Application.Commands.Standard
{
    public class UpdateStandardCommand : IRequest<Shared.Protos.Resource.Standard>
    {
        public int Id { get; set; }
        public string StandardName { get; set; }
    }
}
