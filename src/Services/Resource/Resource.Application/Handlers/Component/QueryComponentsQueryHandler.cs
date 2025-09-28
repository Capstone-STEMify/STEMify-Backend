using Infrastructure.Common.Paging;
using MediatR;
using Resource.Application.Common.Interfaces;
using Resource.Application.Queries.Component;
using Resource.Application.Specifications.Components;
using Shared.Protos.Resource;
using System.Linq.Expressions;

namespace Resource.Application.Handlers.Component
{
    public class QueryComponentsQueryHandler
        : IRequestHandler<QueryComponentsQuery, PagedComponentList>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public QueryComponentsQueryHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedComponentList> Handle(
            QueryComponentsQuery request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var filter = new ComponentParams
                {
                    Search = request.Search,
                    PageNumber = request.PageNumber < 1 ? 1 : request.PageNumber,
                    PageSize = request.PageSize < 1 ? 10 : request.PageSize,
                    OrderBy = request.OrderBy,
                    IsMainComponent = request.IsMainComponent,
                    KitId = request.KitId
                };

                var pageRequest = filter.ToPageRequest();

                Expression<Func<Domain.Entities.Component, bool>> predicate = c =>
                    (
                        string.IsNullOrEmpty(filter.Search)
                        || c.Name.ToLower().Contains(filter.Search)
                    )
                    && (!filter.KitId.HasValue || c.KitId == filter.KitId.Value)
                    && (!filter.IsMainComponent.HasValue
                        || c.IsMainComponent == filter.IsMainComponent.Value)
                    ;

                Expression<Func<Domain.Entities.Component, object>>? sortExpression =
                    request.OrderBy?.ToLower() switch
                    {
                        "name" => c => c.Name,
                        _ => c => c.Name,
                    };

                var paged = await _unitOfWork.Components.GetByPageFilter(
                    pageRequest,
                    sortExpression: sortExpression,
                    predicate: predicate,
                    cancellationToken: cancellationToken
                );

                var response = new PagedComponentList
                {
                    TotalCount = paged.TotalCount,
                    PageNumber = paged.PageNumber,
                    PageSize = paged.PageSize,
                    TotalPages = paged.TotalPages,
                };

                foreach (var component in paged.Items)
                {
                    var ComponentResponse = new ComponentResponse
                    {
                        Id = component.Id,
                        KitId = component.KitId,
                        ImageUrl = component.ImageUrl,
                        Description = component.Description,
                        IsMainComponent = component.IsMainComponent,
                        Quantity = component.Quantity,
                        Name = component.Name,
                    };

                    response.Items.Add(ComponentResponse);
                }

                return response;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while retrieving the Component list: {ex.Message}",
                    ex
                );
            }
        }
    }
}
