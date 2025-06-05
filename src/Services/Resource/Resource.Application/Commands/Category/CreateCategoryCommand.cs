using MediatR;
using Shared.Protos.Resource;

namespace Resource.Application.Commands.Category
{
    public class CreateCategoryCommand : IRequest<Shared.Protos.Resource.Category>
    {
        public string CategoryName { get; set; }
        public string Slug { get; set; }
    }
}
