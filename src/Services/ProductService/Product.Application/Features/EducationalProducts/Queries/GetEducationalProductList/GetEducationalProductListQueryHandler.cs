using Infrastructure.Common.Paging;
using MediatR;
using Product.Application.Common.Interfaces;
using Product.Domain.Entities;
using Shared.Protos.Product;
using Shared.Protos.Resource;
using System.Linq.Expressions;

namespace Product.Application.Features.EducationalProducts.Queries.GetEducationalProductList
{
    public class GetEducationalProductListQueryHandler : IRequestHandler<GetEducationalProductListQuery, GrpcPagedEducationalProductsResponse>
    {
        private readonly IProductUnitOfWork _unitOfWork;
        public GetEducationalProductListQueryHandler(IProductUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<GrpcPagedEducationalProductsResponse> Handle(GetEducationalProductListQuery request, CancellationToken cancellationToken)
        {
            // Build sort expression dynamically
            Expression<Func<EducationalProduct, object>> sortExpression = request.OrderBy?.ToLower() switch
            {
                "price" => p => p.Price,
                "name" => p => p.Name,
                "createddate" => p => p.CreatedDate,
                _ => p => p.CreatedDate // default
            };

            // Build predicate filter
            Expression<Func<EducationalProduct, bool>> predicate = p =>
                (!request.Status.HasValue || p.Status == request.Status.Value) &&
                (!request.MinPrice.HasValue || p.Price >= request.MinPrice.Value) &&
                (!request.MaxPrice.HasValue || p.Price <= request.MaxPrice.Value) &&
                (string.IsNullOrWhiteSpace(request.Search) || p.Name.ToLower().Contains(request.Search));

            // Define projection function
            Func<IQueryable<EducationalProduct>, IQueryable<GrpcEducationalProductModel>> projectionFunc = query =>
                query.Select(p => new GrpcEducationalProductModel
                {
                    Id = p.Id,
                    ResourceId = p.ResourceId,
                    ResourceType = p.ResourceType.ToString(),
                    Price = (long)p.Price,
                    Name = p.Name,
                    Description = p.Description,
                    ImageUrl = p.ImageUrl,
                    Sku = p.Sku,
                    Status = p.Status.ToString()
                });


            var pagedProducts = await _unitOfWork.EducationalProducts.GetByPageFilter(
                pageRequest: new PageRequest
                {
                    PageNumber = request.PageNumber ?? 1,
                    PageSize = request.PageSize ?? 10,
                },
                projectionFunc: projectionFunc,
                sortExpression: sortExpression,
                predicate: predicate,
                descending: request.IsDescending,
                cancellationToken: cancellationToken
            );

            // Map to PagedLessonAssetList Grpc model
            var response = new GrpcPagedEducationalProductsResponse
            {
                Items =
                {
                    pagedProducts.Items,
                },
                PageNumber = pagedProducts.PageNumber,
                PageSize = pagedProducts.PageSize,
                TotalCount = pagedProducts.TotalCount,
                TotalPages = pagedProducts.TotalPages
            };
            return response;

        }
    }
}
