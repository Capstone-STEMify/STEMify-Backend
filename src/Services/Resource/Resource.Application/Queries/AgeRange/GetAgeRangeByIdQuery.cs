using MediatR;

namespace Resource.Application.Queries.AgeRange
{
    public class GetAgeRangeByIdQuery : IRequest<Shared.Protos.Resource.AgeRange>
    {
        public int Id { get; set; }

        public GetAgeRangeByIdQuery(int id)
        {
            Id = id;
        }
    }
}
