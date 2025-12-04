using Google.Protobuf.WellKnownTypes;
using Infrastructure.Common.Paging;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Order.Application.Common.Interfaces;
using Order.Application.Common.Interfaces.Cache;
using Order.Application.Common.Interfaces.Grpc;
using Order.Domain.Entities;
using Shared.Protos.Order;
using Shared.Protos.User;
using System.Linq.Expressions;

namespace Order.Application.Queries.LicenseAssignments.GetLicenseAssignmentList
{
    public class GetLicenseAssignmentListQueryHandler
        : IRequestHandler<GetLicenseAssignmentListQuery, GrpcPagedLicenseAssignmentResponse>
    {
        private readonly IOrderUnitOfWork _unitOfWork;
        private readonly IUserCacheService _userCacheService;
        private readonly IGrpcUserClient _grpcUserClient;

        public GetLicenseAssignmentListQueryHandler(
            IOrderUnitOfWork unitOfWork, 
            IUserCacheService userCacheService,
            IGrpcUserClient grpcUserClient)
        {
            _unitOfWork = unitOfWork;
            _userCacheService = userCacheService;
            _grpcUserClient = grpcUserClient;
        }

        public async Task<GrpcPagedLicenseAssignmentResponse> Handle(
            GetLicenseAssignmentListQuery request,
            CancellationToken cancellationToken
        )
        {
            var search = request.Search?.ToLower();

            Expression<Func<LicenseAssignment, bool>> predicate = c =>
                (string.IsNullOrEmpty(search) || c.OrganizationUserId.Contains(search)) &&
                (!request.Status.HasValue || c.Status == request.Status.Value) &&
                (!request.Type.HasValue || c.LicenseType == request.Type.Value) &&
                (string.IsNullOrEmpty(request.UserId) || c.OrganizationUserId == request.UserId) &&
                (!request.OrganizationSubscriptionOrderId.HasValue || c.OrganizationSubscriptionOrderId == request.OrganizationSubscriptionOrderId.Value);

            Expression<Func<LicenseAssignment, object>>? sortExpression =
                request.OrderBy?.ToLower() switch
                {
                    "status" => c => c.Status,
                    "type" => c => c.LicenseType,
                    _ => c => c.AssignedAt,
                };

            Func<IQueryable<LicenseAssignment>, IQueryable<LicenseAssignment>> projectionFunc = query =>
               query
                   .Include(q => q.OrganizationSubscriptionOrder)
                   .ThenInclude(o => o.Organization);

            var paged = await _unitOfWork.LicenseAssignments.GetByPageFilter(
                projectionFunc: projectionFunc,
                pageRequest: new PageRequest
                {
                    PageNumber = request.PageNumber ?? 1,
                    PageSize = request.PageSize ?? 10,
                },
                sortExpression: sortExpression,
                predicate: predicate,
                cancellationToken: cancellationToken
            );

            var response = new GrpcPagedLicenseAssignmentResponse
            {
                TotalCount = paged.TotalCount,
                PageNumber = paged.PageNumber,
                PageSize = paged.PageSize,
                TotalPages = paged.TotalPages,
            };

            foreach (var item in paged.Items)
            {
                GrpcUserResponse? user = null;
                if (Guid.TryParse(item.OrganizationUserId, out var organizationUserId))
                {
                    try
                    {
                        var orgUserResponse = await _grpcUserClient.GetOrganizationUserByIdAsync(
                            organizationUserId, 
                            cancellationToken);
                        
                        if (orgUserResponse != null && !string.IsNullOrWhiteSpace(orgUserResponse.UserId))
                        {
                            if (Guid.TryParse(orgUserResponse.UserId, out var userId))
                            {
                                user = await _userCacheService.GetByIdAsync(userId, cancellationToken);
                            }
                        }
                    }
                    catch
                    {
                    }
                }

                var licenseAssignment = new GrpcLicenseAssignmentDetail
                {
                    Id = item.Id,
                    OrganizationSubscriptionOrderId = item.OrganizationSubscriptionOrderId,
                    OrganizationId = item.OrganizationSubscriptionOrder.OrganizationId,
                    OrganizationImageUrl = item.OrganizationSubscriptionOrder.Organization.ImageUrl,
                    OrganizationName = item.OrganizationSubscriptionOrder.Organization.Name,
                    PlanName = item.OrganizationSubscriptionOrder.PlanName,
                    OrganizationUserId = item.OrganizationUserId,
                    Status = item.Status.ToString(),
                    Type = item.LicenseType.ToString(),
                    AssignedAt = Timestamp.FromDateTimeOffset(item.AssignedAt),
                    RevokedAt = item.RevokedAt.HasValue
                        ? Timestamp.FromDateTimeOffset(item.RevokedAt.Value)
                        : null,
                    User = user
                };
                response.Items.Add(licenseAssignment);
            }

            return response;
        }
    }
}