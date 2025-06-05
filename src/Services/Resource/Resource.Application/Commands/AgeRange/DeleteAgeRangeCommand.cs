using MediatR;

namespace Resource.Application.Commands.AgeRange
{
    public class DeleteAgeRangeCommand : IRequest
    {
        public int Id { get; set; }
    }
}
