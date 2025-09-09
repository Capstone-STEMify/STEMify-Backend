using MediatR;
using Shared.Protos.Resource;

namespace Resource.Application.Queries.Kit
{
    public class GetKitListQuery : IRequest<KitList> { }
}
