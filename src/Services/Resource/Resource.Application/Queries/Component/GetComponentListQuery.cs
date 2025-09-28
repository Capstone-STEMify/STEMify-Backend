using MediatR;
using Shared.Protos.Resource;

namespace Resource.Application.Queries.Component
{
    public class GetComponentListQuery : IRequest<ComponentList> { }
}
