using MediatR;

namespace Resource.Application.Queries.Category
{
    public class GetCategoryListQuery : IRequest<List<Shared.Protos.Resource.Category>>
    {
    }
}
