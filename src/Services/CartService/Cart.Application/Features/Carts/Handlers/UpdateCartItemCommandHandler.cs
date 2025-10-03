using Cart.Application.Common.Interfaces;
using Cart.Application.Common.Interfaces.Cache;
using Cart.Application.Features.Carts.Commands;
using Cart.Application.Specifications;
using MediatR;
using Shared.Protos.Cart;

namespace Cart.Application.Features.Carts.Handlers
{
    public class UpdateCartItemCommandHandler : IRequestHandler<UpdateCartItemCommand, CartResponse>
    {
        private readonly ICartUnitOfWork _unitOfWork;
        private readonly IProductCacheService _productCacheService;
        private readonly IMediator _mediator;

        public UpdateCartItemCommandHandler(
            ICartUnitOfWork unitOfWork,
            IProductCacheService productCacheService,
            IMediator mediator)
        {
            _unitOfWork = unitOfWork;
            _productCacheService = productCacheService;
            _mediator = mediator;
        }

        public async Task<CartResponse> Handle(
            UpdateCartItemCommand request,
            CancellationToken cancellationToken)
        {
            // Verify product exists
            var product = await _productCacheService.GetByIdAsync(request.ProductId, cancellationToken);
            if (product == null)
            {
                throw new Exception($"Product with ID {request.ProductId} not found");
            }

            // Handle cookie cart
            if (request.Quantity > 0)
            {
                await _unitOfWork.Carts.SaveCartToCookieAsync(request.ProductId, request.UserId);
            }
            else
            {
                await _unitOfWork.Carts.RemoveCourseFromCookieCartAsync(request.ProductId, request.UserId);
            }

            // Handle authenticated user's database cart
            if (!string.IsNullOrEmpty(request.UserId))
            {
                if (!Guid.TryParse(request.UserId, out var userId))
                {
                    throw new Exception("Invalid user id");
                }

                var spec = new CartByUserIdSpecification(request.UserId);
                var cart = await _unitOfWork.Carts.FirstOrDefaultAsync(spec, cancellationToken);

                if (cart == null)
                {
                    // Create new cart
                    cart = new Domain.Entities.Cart
                    {
                        UserId = request.UserId,
                        CartItems = new List<Domain.Entities.CartItem>()
                    };
                    await _unitOfWork.Carts.AddAsync(cart, cancellationToken);
                }

                // Find existing cart item
                var existingItem = cart.CartItems.FirstOrDefault(ci => ci.ProductId == request.ProductId);

                if (request.Quantity > 0)
                {
                    if (existingItem != null)
                    {
                        // Update quantity
                        existingItem.Quantity = request.Quantity;
                    }
                    else
                    {
                        // Add new item
                        cart.CartItems.Add(new Domain.Entities.CartItem
                        {
                            ProductId = request.ProductId,
                            Quantity = request.Quantity,
                            CartId = cart.Id
                        });
                    }
                }
                else
                {
                    // Remove item if quantity is 0 or negative
                    if (existingItem != null)
                    {
                        cart.CartItems.Remove(existingItem);
                    }
                }

                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }

            // Return updated cart
            var getCartQuery = new Queries.GetCartQuery { UserId = request.UserId };
            return await _mediator.Send(getCartQuery, cancellationToken);
        }
    }
}