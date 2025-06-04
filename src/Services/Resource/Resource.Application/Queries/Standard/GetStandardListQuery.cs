using MediatR;

namespace Resource.Application.Queries.Standard
{
    public class GetStandardListQuery : IRequest<List<Shared.Protos.Resource.Standard>>
    {
    }
}
