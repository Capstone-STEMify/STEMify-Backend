using MediatR;
using Shared.Protos.Resource;

namespace Resource.Application.Queries.AgeRange
{
    public class GetAgeRangeByIdQuery : IRequest<AgeRangeResponse>
    {
        public int Id { get; set; }

        public GetAgeRangeByIdQuery(int id)
        {
            Id = id;
        }
    }
}
