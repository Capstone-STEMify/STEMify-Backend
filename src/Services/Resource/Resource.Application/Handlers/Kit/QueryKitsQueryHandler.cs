using Infrastructure.Common.Paging;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Resource.Application.Common.Interfaces;
using Resource.Application.Queries.Kit;
using Resource.Application.Specifications.Kits;
using Shared.Protos.Resource;
using System.Linq.Expressions;

namespace Resource.Application.Handlers.Kit
{
    public class QueryKitsQueryHandler
        : IRequestHandler<QueryKitsQuery, PagedKitList>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public QueryKitsQueryHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedKitList> Handle(
            QueryKitsQuery request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var filter = new KitParams
                {
                    Search = request.Search,
                    PageNumber = request.PageNumber < 1 ? 1 : request.PageNumber,
                    PageSize = request.PageSize < 1 ? 10 : request.PageSize,
                    OrderBy = request.OrderBy,
                };

                var pageRequest = filter.ToPageRequest();

                Expression<Func<Domain.Entities.Kit, bool>> predicate = c =>
                    (
                        string.IsNullOrEmpty(filter.Search)
                        || c.Name.ToLower().Contains(filter.Search)
                    );

                Expression<Func<Domain.Entities.Kit, object>>? sortExpression =
                    request.OrderBy?.ToLower() switch
                    {
                        "name" => c => c.Name,
                        _ => c => c.Name,
                    };

                var paged = await _unitOfWork.Kits.GetByPageFilter(
                    pageRequest,
                    query =>
                        query
                            .Include(c => c.KitImages)
                            .Select(kit => new KitResponseV2
                            {
                                Id = kit.Id,
                                Name = kit.Name,
                                TotalComponents = kit.TotalComponents,
                                Description = kit.Description,
                                ImageUrl = kit.KitImages.OrderBy(x => x.Id).Select(x => x.ImageUrl).FirstOrDefault(),
                                AltText = kit.KitImages.OrderBy(x => x.Id).Select(x => x.AltText).FirstOrDefault(),
                                CreatedDate = Google.Protobuf.WellKnownTypes.Timestamp.FromDateTimeOffset(
                                    kit.CreatedDate
                                ),
                                LastModifiedDate =
                                    kit.LastModifiedDate != null
                                        ? Google.Protobuf.WellKnownTypes.Timestamp.FromDateTimeOffset(
                                            kit.LastModifiedDate.Value
                                        )
                                        : null,
                            }),
                    sortExpression: sortExpression,
                    predicate: predicate,
                    cancellationToken: cancellationToken
                );

                var response = new PagedKitList
                {
                    TotalCount = paged.TotalCount,
                    PageNumber = paged.PageNumber,
                    PageSize = paged.PageSize,
                    TotalPages = paged.TotalPages,
                };
                response.Items.AddRange(paged.Items);

                return response;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while retrieving the Kit list: {ex.Message}",
                    ex
                );
            }
        }
    }
}
