using MediatR;

namespace Resource.Application.Commands.AgeRange
{
    public class CreateAgeRangeCommand : IRequest<Shared.Protos.Resource.AgeRange>
    {
        public string AgeRangeLabel { get; set; }
        public int MinAge { get; set; }
        public int MaxAge { get; set; }
    }
}
