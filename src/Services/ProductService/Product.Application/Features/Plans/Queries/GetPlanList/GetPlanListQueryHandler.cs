using Google.Protobuf.WellKnownTypes;
using Infrastructure.Common.Paging;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Product.Application.Common.Interfaces;
using Product.Application.Common.Interfaces.Cache;
using Product.Domain.Entities;
using Shared.Protos.Product;
using System.Linq.Expressions;

namespace Product.Application.Features.Plans.Queries.GetPlanList
{
    public class GetPlanListQueryHandler
    : IRequestHandler<GetPlanListQuery, GrpcPagedPlanResponse>
    {
        private readonly IProductUnitOfWork _unitOfWork;
        private readonly ICurriculumCacheService _curriculumCacheService;

        public GetPlanListQueryHandler(IProductUnitOfWork unitOfWork, ICurriculumCacheService curriculumCacheService)
        {
            _unitOfWork = unitOfWork;
            _curriculumCacheService = curriculumCacheService;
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
                    _ => c => c.MaxTeacherSeats,
                };

            Func<IQueryable<Plan>, IQueryable<GrpcPlanDetail>> projectionFunc = query =>
                query
                    .Include(p => p.PlanCurriculums)
                    .Include(p => p.PlanBillingCycles)
                    .Select(plan => new GrpcPlanDetail
                    {
                        Id = plan.Id,
                        Name = plan.Name,
                        Description = plan.Description ?? string.Empty,
                        AccessSupportDetail = plan.AccessSupportDetail ?? string.Empty,
                        CurriculumCount = plan.CurriculumCount,
                        MaxTeacherSeats = plan.MaxTeacherSeats ?? 0,
                        MaxStudentSeats = plan.MaxStudentSeats ?? 0,
                        CreatedDate = Timestamp.FromDateTimeOffset(plan.CreatedDate),
                        LastModifiedDate = plan.LastModifiedDate != null
                            ? Timestamp.FromDateTimeOffset(plan.LastModifiedDate.Value)
                            : null,
                        Curriculums = { plan.PlanCurriculums.Select(pc => new GrpcPlanCurriculumModel { Id = pc.CurriculumId }) },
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

            var items = paged.Items.ToList();
            var enrichmentTasks = new List<Task>();

            foreach (var item in items)
            {
                foreach (var curr in item.Curriculums)
                {
                    enrichmentTasks.Add(EnrichCurriculumAsync(curr, cancellationToken));
                }
            }

            if (enrichmentTasks.Count > 0)
                await Task.WhenAll(enrichmentTasks);

            var response = new GrpcPagedPlanResponse
            {
                TotalCount = paged.TotalCount,
                PageNumber = paged.PageNumber,
                PageSize = paged.PageSize,
                TotalPages = paged.TotalPages,
            };

            response.Items.AddRange(items);

            return response;
        }

        private async Task EnrichCurriculumAsync(GrpcPlanCurriculumModel curr, CancellationToken cancellationToken)
        {
            try
            {
                var curriculum = await _curriculumCacheService.GetCurriculumByIdAsync(curr.Id, cancellationToken);
                if (curriculum != null)
                {
                    curr.Name = curriculum.Title ?? "Unknown";
                    curr.ImageUrl = curriculum.ImageUrl ?? string.Empty;
                }
            }
            catch
            {
                curr.Name = curr.Name ?? "Unknown";
                curr.ImageUrl = curr.ImageUrl ?? string.Empty;
            }
        }
    }
}