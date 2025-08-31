using MediatR;
using Resource.Application.Common.Interfaces;
using Resource.Application.Queries.KitImage;
using Resource.Application.Specifications.KitImages;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.KitImage
{
    public class GetKitImageByIdQueryHandler
        : IRequestHandler<GetKitImageByIdQuery, KitImageResponse>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public GetKitImageByIdQueryHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<KitImageResponse> Handle(
            GetKitImageByIdQuery request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var spec = new KitImageByIdSpecification(request.Id);
                var kit = await _unitOfWork.KitImages.FirstOrDefaultAsync(
                    spec,
                    cancellationToken
                );

                if (kit == null)
                    throw new KeyNotFoundException($"KitImage with ID {request.Id} not found.");

                var response = new KitImageResponse()
                {
                    Id = kit.Id,
                    KitId = kit.KitId,
                    ImageUrl = kit.ImageUrl,
                    AltText = kit.AltText
                };

                return response;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while retrieving the KitImage: {ex.Message}",
                    ex
                );
            }
        }
    }
}
