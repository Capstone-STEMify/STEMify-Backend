using MediatR;
using Shared.Protos.Resource;

namespace Resource.Application.Queries.Category
{
    public class GetCategoryByIdQuery : IRequest<CategoryResponse>
    {
        public int Id { get; set; }

        public GetCategoryByIdQuery(int id)
        {
            Id = id;
        }
    }
}
