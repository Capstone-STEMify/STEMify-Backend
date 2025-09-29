using MediatR;
using Microsoft.Extensions.Logging;
using Product.Application.Common.Interfaces;
using Product.Application.Common.Interfaces.Cache;
using Shared.Exceptions;
using Shared.Protos.Product;
using System.ComponentModel.DataAnnotations;

namespace Product.Application.Features.EducationalProducts.Commands.CreateEducationalProduct
{
    public class CreateEducationalProductCommandHandler : IRequestHandler<CreateEducationalProductCommand, GrpcEducationalProductResponse>
    {
        private readonly IProductUnitOfWork _unitOfWork;
        private readonly IUserCacheService _userCache;
        private readonly ICourseCacheService _courseCache;
        private readonly ICurriculumCacheService _curriculumCache;
        private readonly ILogger<CreateEducationalProductCommandHandler> _logger;
        public CreateEducationalProductCommandHandler(
            IProductUnitOfWork unitOfWork,
            ILogger<CreateEducationalProductCommandHandler> logger,
            IUserCacheService userCache,
            ICourseCacheService courseCache,
            ICurriculumCacheService curriculumCache)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _userCache = userCache;
            _courseCache = courseCache;
            _curriculumCache = curriculumCache;
        }
        public async Task<GrpcEducationalProductResponse> Handle(CreateEducationalProductCommand request, CancellationToken cancellationToken)
        {
            // Check tồn tại
            var existingProduct = await _unitOfWork.EducationalProducts
                .FindOneAsync(p => p.ResourceId == request.ResourceId && p.ResourceType == request.ResourceType, cancellationToken);

            if (existingProduct != null)
            {
                throw new InvalidOperationException(
                    $"Educational product already exists for {request.ResourceType} with ID {request.ResourceId}."
                );
            }
                
            var user = await _userCache.GetByIdAsync(Guid.Parse(request.CreatedByUserId), cancellationToken);

            var (title, description, imageUrl) = await GetResourceMetadataAsync((ResourceType)request.ResourceType, request.ResourceId, cancellationToken);
            
            var educationalProduct = new Domain.Entities.EducationalProduct
            {
                CreatedByUserId = Guid.Parse(request.CreatedByUserId),
                ResourceId = request.ResourceId,
                ResourceType = request.ResourceType,
                Price = request.Price,
                Name = title,
                Description = description,
                CreatedDate = DateTime.UtcNow,
                ImageUrl = imageUrl,
                Sku = $"EDU-{request.ResourceId:D8}",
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
                Status = educationalProduct.Status.ToString(),
            };
        }

        private async Task<(string Name, string Description, string ImageUrl)> GetResourceMetadataAsync(ResourceType type, int resourceId, CancellationToken cancellationToken)
        {
            return type switch
            {
                ResourceType.Course => await GetCourseMetadataAsync(resourceId, cancellationToken),
                ResourceType.Curriculum => await GetCurriculumMetadataAsync(resourceId, cancellationToken),
                _ => throw new ValidationException($"Unsupported ResourceType: {type}")
            };
        }

        private async Task<(string Name, string Description, string ImageUrl)> GetCourseMetadataAsync(int courseId, CancellationToken cancellationToken)
        {
            var course = await _courseCache.GetByIdAsync(courseId, cancellationToken)
                         ?? throw new NotFoundException($"Course with ID {courseId} not found");

            return (course.Title, course.Description, course.ImageUrl);
        }

        private async Task<(string Name, string Description, string ImageUrl)> GetCurriculumMetadataAsync(int curriculumId, CancellationToken cancellationToken)
        {
            var curriculum = await _curriculumCache.GetCurriculumByIdAsync(curriculumId, cancellationToken)
                             ?? throw new NotFoundException($"Curriculum with ID {curriculumId} not found");

            return (curriculum.Title, curriculum.Description, curriculum.ImageUrl);
        }

    }
}
