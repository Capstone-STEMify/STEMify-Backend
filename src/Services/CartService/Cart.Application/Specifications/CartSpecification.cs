using Ardalis.Specification;

namespace Cart.Application.Specifications
{
    public class CartByUserIdSpecification : Specification<Domain.Entities.Cart>
    {
        public CartByUserIdSpecification(string userId)
        {
            Query
                .Where(c => c.UserId == userId && c.Status == Shared.Enums.CartStatus.Active)
                .Include(c => c.CartItems);
        }
    }
}
