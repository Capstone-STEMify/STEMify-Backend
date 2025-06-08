using MediatR;

namespace Resource.Application.Queries.AgeRange
{
    public class GetAgeRangeListQuery : IRequest<List<Shared.Protos.Resource.AgeRange>>
    {
    }
}
