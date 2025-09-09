using MediatR;
using Resource.Application.Common.Interfaces;
using Resource.Application.Queries.KitImage;
using Resource.Application.Specifications.KitImages;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.KitImage
{
    public class GetKitImageListQueryHandler : IRequestHandler<GetKitImageListQuery, KitImageList>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public GetKitImageListQueryHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<KitImageList> Handle(
            GetKitImageListQuery request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var spec = new KitImageWithIncludesSpecification();
                var kits = await _unitOfWork.KitImages.GetAllAsync(spec, cancellationToken);

                var kitList = new KitImageList();
                foreach (var kit in kits)
                {
                    var response = new KitImageResponse
                    {
                        Id = kit.Id,
                        KitId = kit.KitId,
                        ImageUrl = kit.ImageUrl,
                        AltText = kit.AltText
                    };
                    kitList.KitImages.Add(response);
                }

                return kitList;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while retrieving the KitImage list: {ex.Message}",
                    ex
                );
            }
        }
    }
}
