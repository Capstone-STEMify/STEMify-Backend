using MediatR;

namespace Resource.Application.Commands.Standard
{
    public class DeleteStandardCommand : IRequest
    {
        public int Id { get; set; }
    }
}
