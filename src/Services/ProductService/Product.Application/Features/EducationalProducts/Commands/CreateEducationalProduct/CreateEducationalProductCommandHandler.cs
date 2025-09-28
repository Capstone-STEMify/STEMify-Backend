using MediatR;
using Microsoft.Extensions.Logging;
using Product.Application.Common.Interfaces;
using Product.Application.Common.Interfaces.Cache;
using Shared.Protos.Product;

namespace Product.Application.Features.EducationalProducts.Commands.CreateEducationalProduct
{
    public class CreateEducationalProductCommandHandler : IRequestHandler<CreateEducationalProductCommand, GrpcEducationalProductResponse>
    {
        private readonly IProductUnitOfWork _unitOfWork;
        private readonly IUserCacheService _userCache;
        private readonly ICourseCacheService _courseCache;
        private readonly ILogger<CreateEducationalProductCommandHandler> _logger;
        public CreateEducationalProductCommandHandler(
            IProductUnitOfWork unitOfWork,
            ILogger<CreateEducationalProductCommandHandler> logger,
            IUserCacheService userCache,
            ICourseCacheService courseCache)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _userCache = userCache;
            _courseCache = courseCache;
        }
        public async Task<GrpcEducationalProductResponse> Handle(CreateEducationalProductCommand request, CancellationToken cancellationToken)
        {
            var user = await _userCache.GetByIdAsync(request.CreatedByUserId, cancellationToken);
            var course = await _courseCache.GetByIdAsync(request.ResourceId, cancellationToken);

            var educationalProduct = new Domain.Entities.EducationalProduct
            {
                CreatedByUserId = request.CreatedByUserId,
                ResourceId = request.ResourceId,
                ResourceType = request.ResourceType,
                Price = request.Price,
                Name = course.Title,
                Description = course.Description,
                CreatedDate = DateTime.UtcNow,
                ImageUrl = course.ImageUrl,
                Sku = $"EDU-{course.Id:D8}",
            };

            await _unitOfWork.EducationalProducts.AddAsync(educationalProduct, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Educational product {EducationalProductId} created successfully", educationalProduct.Id);
            return new GrpcEducationalProductResponse
            {
                Id = educationalProduct.Id,
                ResourceId = educationalProduct.ResourceId,
                ResourceType = educationalProduct.ResourceType.ToString(),
                Price = (long) educationalProduct.Price,
                Name = educationalProduct.Name,
                Description = educationalProduct.Description,
                ImageUrl = educationalProduct.ImageUrl,
                Sku = educationalProduct.Sku,
            };
        }
    }
}
