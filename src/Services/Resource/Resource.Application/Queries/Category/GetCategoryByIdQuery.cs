using MediatR;

namespace Resource.Application.Queries.Category
{
    public class GetCategoryByIdQuery : IRequest<Shared.Protos.Resource.Category>
    {
        public int Id { get; set; }

        public GetCategoryByIdQuery(int id)
        {
            Id = id;
        }
    }
}
