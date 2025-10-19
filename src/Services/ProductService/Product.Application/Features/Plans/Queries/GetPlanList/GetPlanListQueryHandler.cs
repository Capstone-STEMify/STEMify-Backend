using Google.Protobuf.WellKnownTypes;
using Infrastructure.Common.Paging;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Product.Application.Common.Interfaces;
using Product.Domain.Entities;
using Shared.Protos.Product;
using System.Linq.Expressions;

namespace Product.Application.Features.Plans.Queries.GetPlanList
{
    public class GetPlanListQueryHandler
    : IRequestHandler<GetPlanListQuery, GrpcPagedPlanResponse>
    {
        private readonly IProductUnitOfWork _unitOfWork;

        public GetPlanListQueryHandler(IProductUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<GrpcPagedPlanResponse> Handle(
            GetPlanListQuery request,
            CancellationToken cancellationToken
        )
        {
            var search = request.Search?.ToLower();

            Expression<Func<Plan, bool>> predicate = c =>
                string.IsNullOrEmpty(search) ||
                c.Name.ToLower().Contains(search) ||
                (c.Description != null && c.Description.ToLower().Contains(search)) ||
                (c.AccessSupportDetail != null && c.AccessSupportDetail.ToLower().Contains(search));

            Expression<Func<Plan, object>>? sortExpression =
                request.OrderBy?.ToLower() switch
                {
                    "name" => c => c.Name,
                    _ => c => c.MinStudentSeats,
                };

            Func<IQueryable<Plan>, IQueryable<GrpcPlanModel>> projectionFunc = query =>
                query
                    .Include(p => p.PlanCurriculums)
                    .Select(plan => new GrpcPlanModel
                    {
                        Id = plan.Id,
                        Name = plan.Name,
                        Description = plan.Description ?? string.Empty,
                        AccessSupportDetail = plan.AccessSupportDetail ?? string.Empty,
                        CurriculumCount = plan.CurriculumCount,
                        MinStudentSeats = plan.MinStudentSeats,
                        MaxStudentSeats = plan.MaxStudentSeats,
                        CreatedDate = Timestamp.FromDateTimeOffset(plan.CreatedDate),
                        LastModifiedDate = plan.LastModifiedDate != null
                            ? Timestamp.FromDateTimeOffset(plan.LastModifiedDate.Value)
                            : null,
                        CurriculumIds = { plan.PlanCurriculums.Select(pc => pc.CurriculumId) }
                    });

            var paged = await _unitOfWork.Plans.GetByPageFilter(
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

            var response = new GrpcPagedPlanResponse
            {
                TotalCount = paged.TotalCount,
                PageNumber = paged.PageNumber,
                PageSize = paged.PageSize,
                TotalPages = paged.TotalPages,
            };
            response.Items.AddRange(paged.Items);

            return response;
        }
    }
}