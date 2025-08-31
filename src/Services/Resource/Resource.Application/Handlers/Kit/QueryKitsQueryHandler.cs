using System.Linq.Expressions;
using Infrastructure.Common.Paging;
using MediatR;
using Resource.Application.Common.Interfaces;
using Resource.Application.Queries.Kit;
using Resource.Application.Specifications.Kits;
using Shared.Protos.Resource;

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

                foreach (var Kit in paged.Items)
                {
                    var KitResponse = new KitResponse
                    {
                        Id = Kit.Id,
                        Name = Kit.Name,
                        Description = Kit.Description
                    };

                    response.Items.Add(KitResponse);
                }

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
