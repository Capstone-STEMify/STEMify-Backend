using Infrastructure.Common.Paging;
using MediatR;
using Resource.Application.Common.Interfaces;
using Resource.Application.Queries.KitImage;
using Resource.Application.Specifications.KitImages;
using Shared.Protos.Resource;
using System.Linq.Expressions;

namespace Resource.Application.Handlers.KitImage
{
    public class QueryKitImagesQueryHandler
        : IRequestHandler<QueryKitImagesQuery, PagedKitImageList>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public QueryKitImagesQueryHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedKitImageList> Handle(
            QueryKitImagesQuery request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var filter = new KitImageParams
                {
                    Search = request.Search,
                    PageNumber = request.PageNumber < 1 ? 1 : request.PageNumber,
                    PageSize = request.PageSize < 1 ? 10 : request.PageSize,
                    OrderBy = request.OrderBy,
                    KitId = request.KitId
                };

                var pageRequest = filter.ToPageRequest();

                Expression<Func<Domain.Entities.KitImage, bool>> predicate = c =>
                    (
                        string.IsNullOrEmpty(filter.Search)
                        || c.AltText.ToLower().Contains(filter.Search)
                    )
                    && (!filter.KitId.HasValue || c.KitId == filter.KitId.Value)
                    ;

                Expression<Func<Domain.Entities.KitImage, object>>? sortExpression =
                    request.OrderBy?.ToLower() switch
                    {
                        "name" => c => c.AltText,
                        _ => c => c.AltText,
                    };

                var paged = await _unitOfWork.KitImages.GetByPageFilter(
                    pageRequest,
                    sortExpression: sortExpression,
                    predicate: predicate,
                    cancellationToken: cancellationToken
                );

                var response = new PagedKitImageList
                {
                    TotalCount = paged.TotalCount,
                    PageNumber = paged.PageNumber,
                    PageSize = paged.PageSize,
                    TotalPages = paged.TotalPages,
                };

                foreach (var KitImage in paged.Items)
                {
                    var KitImageResponse = new KitImageResponse
                    {
                        Id = KitImage.Id,
                        KitId = KitImage.KitId,
                        ImageUrl = KitImage.ImageUrl,
                        AltText = KitImage.AltText
                    };

                    response.Items.Add(KitImageResponse);
                }

                return response;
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
