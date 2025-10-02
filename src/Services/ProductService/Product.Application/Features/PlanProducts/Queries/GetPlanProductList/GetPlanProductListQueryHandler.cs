using Infrastructure.Common.Paging;
using MediatR;
using Product.Application.Common.Interfaces;
using Product.Domain.Entities;
using Shared.Protos.Product;
using System.Linq.Expressions;

namespace Product.Application.Features.PlanProducts.Queries.GetPlanProductList
{
    public class GetPlanProductListQueryHandler : IRequestHandler<GetPlanProductListQuery, GrpcPagedPlanProductsResponse>
    {
        private readonly IProductUnitOfWork _unitOfWork;
        public GetPlanProductListQueryHandler(IProductUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<GrpcPagedPlanProductsResponse> Handle(GetPlanProductListQuery request, CancellationToken cancellationToken)
        {
            // Build sort expression dynamically
            Expression<Func<PlanProduct, object>> sortExpression = request.OrderBy?.ToLower() switch
            {
                "price" => p => p.PricePerSeat,
                "createddate" => p => p.CreatedDate,
                _ => p => p.PricePerSeat // default
            };

            // Build predicate filter
            Expression<Func<PlanProduct, bool>> predicate = p =>
                (!request.Status.HasValue || p.Status == request.Status.Value) &&
                (!request.AudienceType.HasValue || p.AudienceType >= request.AudienceType.Value) &&
                (string.IsNullOrWhiteSpace(request.Search) || p.Name.ToLower().Contains(request.Search));

            // Define projection function
            Func<IQueryable<PlanProduct>, IQueryable<GrpcPlanProductModel>> projectionFunc = query =>
                query.Select(p => new GrpcPlanProductModel
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    ImageUrl = p.ImageUrl,
                    Status = p.Status.ToString(),
                    MinSeats = p.MinSeats,
                    MaxSeats = p.MaxSeats,
                    PricePerSeat = (long)p.PricePerSeat,
                    BillingCycle = p.BillingCycle.ToString(),
                    AutoRenew = p.AutoRenew,
                    HasFreeTrial = p.HasFreeTrial,
                    FreeTrialDays = p.TrialPeriodInDays,
                    AudienceType = p.AudienceType.ToString(),
                });


            var pagedProducts = await _unitOfWork.PlanProducts.GetByPageFilter(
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
            var response = new GrpcPagedPlanProductsResponse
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
