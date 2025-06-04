using MediatR;
using Shared.Protos.Resource;

namespace Resource.Application.Commands.Category
{
    public class UpdateCategoryCommand : IRequest<Shared.Protos.Resource.Category>
    {
        public int Id { get; set; }
        public string CategoryName { get; set; }
        public string Slug { get; set; }
    }
}
