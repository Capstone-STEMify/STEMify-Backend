using MediatR;
using Resource.Application.Common.Interfaces;
using Resource.Application.Queries.Kit;
using Resource.Application.Specifications.Kits;
using Resource.Domain.Entities;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Kit
{
    public class GetKitByIdQueryHandler
        : IRequestHandler<GetKitByIdQuery, KitDetail>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public GetKitByIdQueryHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<KitDetail> Handle(
            GetKitByIdQuery request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var spec = new KitByIdSpecification(request.Id);
                var kit = await _unitOfWork.Kits.FirstOrDefaultAsync(
                    spec,
                    cancellationToken
                );

                if (kit == null)
                    throw new KeyNotFoundException($"Kit with ID {request.Id} not found.");

                var response = new KitDetail()
                {
                    Id = kit.Id,
                    Description = kit.Description,
                    Name = kit.Name,
                    Images = { kit.KitImages.Select(img => new KitImageDetail
                    {
                        ImageUrl = img.ImageUrl,
                        AltText = img.AltText
                    }) },
                    TotalComponents = kit.TotalComponents,
                    Components = { kit.Components.Select(c => new KitComponentDetail
                    {
                        Id = c.Id,
                        Quantity = c.Quantity,
                        Name = c.Name,
                        Description = c.Description,
                        ImageUrl = c.ImageUrl,
                        IsMainComponent = c.IsMainComponent
                    }) },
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

                return response;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while retrieving the Kit: {ex.Message}",
                    ex
                );
            }
        }
    }
}
