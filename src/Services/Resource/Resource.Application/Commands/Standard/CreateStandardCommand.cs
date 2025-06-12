using MediatR;

namespace Resource.Application.Commands.Standard
{
    public class CreateStandardCommand : IRequest<Shared.Protos.Resource.Standard>
    {
        public string StandardName { get; set; }
    }
}
