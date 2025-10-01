using Contracts.Abstractions.Services;
using MediatR;
using Product.Application.Common.Interfaces;
using Shared.DTOs.Cloudinary;
using Shared.Protos.Product;

namespace Product.Application.Features.KitProducts.Commands.CreateKitProduct
{
    public class CreateKitProductCommandHandler : IRequestHandler<CreateKitProductCommand, KitResponse>
    {
        private readonly IProductUnitOfWork _unitOfWork;
        private readonly ICloudinaryService _cloudinaryService;

        public CreateKitProductCommandHandler(IProductUnitOfWork unitOfWork, ICloudinaryService cloudinaryService)
        {
            _unitOfWork = unitOfWork;
            _cloudinaryService = cloudinaryService;
        }

        public async Task<KitResponse> Handle(CreateKitProductCommand request, CancellationToken cancellationToken)
        {
            var components = new List<Domain.Entities.Component>();

            foreach (var c in request.Components)
            {
                string imageUrl = await UploadComponentImageAsync(c.ImageBytes, c.Name, cancellationToken);

                components.Add(new Domain.Entities.Component
                {
                    Quantity = c.Quantity,
                    Name = c.Name,
                    Description = c.Description,
                    ImageUrl = imageUrl,
                    IsMainComponent = c.IsMainComponent,
                });
            }

            var kit = new Domain.Entities.KitProduct
            {
                Name = request.Name,
                Description = request.Description,
                AgeRangeId = request.AgeRangeId,
                Dimensions = request.Dimensions,
                CreatedByUserId = Guid.Parse(request.CreatedByUserId),
                IsPreOrder = request.IsPreOrder,
                StockQuantity = request.StockQuantity,
                Weight = request.Weight,
                Sku = request.Sku,
                Price = request.Price,
                Components = components,
                TotalComponents = components.Count,
            };

            kit.KitImages = await UploadKitImagesAsync(request, kit.Id, cancellationToken);

            await _unitOfWork.KitProducts.AddAsync(kit, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return new KitResponse()
            {
                Id = kit.Id,
                Name = kit.Name,
                Description = kit.Description,
                TotalComponents = kit.TotalComponents,
                CreatedDate = Google.Protobuf.WellKnownTypes.Timestamp.FromDateTimeOffset(
                    kit.CreatedDate
                ),
                LastModifiedDate =
                    kit.LastModifiedDate != null
                        ? Google.Protobuf.WellKnownTypes.Timestamp.FromDateTimeOffset(
                            kit.LastModifiedDate.Value
                        )
                        : null,
            };

        }

        private async Task<List<Domain.Entities.KitImage>> UploadKitImagesAsync(
            CreateKitProductCommand request,
            int kitId,
            CancellationToken cancellationToken)
        {
            var kitImages = new List<Domain.Entities.KitImage>();

            if (request.Images == null || request.Images.Count == 0)
                return kitImages;

            foreach (var imageDto in request.Images)
            {
                if (imageDto?.ImageBytes == null || imageDto.ImageBytes.Length == 0)
                    continue;

                var uploadRequest = new UploadImageBytesRequest
                {
                    FileBytes = imageDto.ImageBytes,
                    FileName = $"{request.Name}-{Guid.NewGuid()}",
                };

                var imageUrl = (await _cloudinaryService.UploadImageAsync(uploadRequest)).AssetUrl;

                kitImages.Add(new Domain.Entities.KitImage
                {
                    KitId = kitId,
                    ImageUrl = imageUrl,
                    AltText = imageDto.AltText
                });
            }

            return kitImages;
        }

        private async Task<string> UploadComponentImageAsync(byte[] imageBytes, string name, CancellationToken cancellationToken)
        {
            if (imageBytes == null || imageBytes.Length == 0)
                return string.Empty;

            var uploadRequest = new UploadImageBytesRequest
            {
                FileBytes = imageBytes,
                FileName = $"{name}-component"
            };

            var result = await _cloudinaryService.UploadImageAsync(uploadRequest);
            return result.AssetUrl;
        }
    }
}
