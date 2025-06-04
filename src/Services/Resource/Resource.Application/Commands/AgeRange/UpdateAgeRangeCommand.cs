using MediatR;

namespace Resource.Application.Commands.AgeRange
{
    public class UpdateAgeRangeCommand : IRequest<Shared.Protos.Resource.AgeRange>
    {
        public int Id { get; set; }
        public string AgeRangeLabel { get; set; }
        public int MinAge { get; set; }
        public int MaxAge { get; set; }
    }
}
