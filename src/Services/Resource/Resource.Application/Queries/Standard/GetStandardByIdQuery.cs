using MediatR;
using Shared.Protos.Resource;

namespace Resource.Application.Queries.Standard
{
    public class GetStandardByIdQuery : IRequest<Shared.Protos.Resource.Standard>
    {
        public int Id { get; set; }

        public GetStandardByIdQuery(int id)
        {
            Id = id;
        }
    }
}
