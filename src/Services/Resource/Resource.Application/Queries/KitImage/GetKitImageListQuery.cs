using MediatR;
using Shared.Protos.Resource;

namespace Resource.Application.Queries.KitImage
{
    public class GetKitImageListQuery : IRequest<KitImageList> { }
}
