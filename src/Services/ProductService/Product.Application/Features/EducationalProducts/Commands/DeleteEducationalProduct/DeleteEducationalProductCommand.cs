using MediatR;

namespace Product.Application.Features.EducationalProducts.Commands.DeleteKitProduct
{
    public class DeleteEducationalProductCommand : IRequest<bool>
    {
        public int Id { get; set; }
    }
}
