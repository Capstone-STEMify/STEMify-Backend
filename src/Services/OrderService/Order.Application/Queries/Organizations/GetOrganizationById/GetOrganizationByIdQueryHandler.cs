using Google.Protobuf.WellKnownTypes;
using MediatR;
using Order.Application.Common.Interfaces;
using Order.Application.Specifications;
using Shared.Protos.Order;

namespace Order.Application.Queries.Organizations.GetOrganizationById
{
    public class GetOrganizationByIdQueryHandler
        : IRequestHandler<GetOrganizationByIdQuery, GrpcOrganizationDetail>
    {
        private readonly IOrderUnitOfWork _unitOfWork;

        public GetOrganizationByIdQueryHandler(IOrderUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<GrpcOrganizationDetail> Handle(
            GetOrganizationByIdQuery request,
            CancellationToken cancellationToken
        )
        {
            var spec = new OrganizationByIdSpecification(request.Id);

            var organization = await _unitOfWork.Organizations.FirstOrDefaultAsync(spec, cancellationToken);

            if (organization == null)
            {
                throw new KeyNotFoundException($"Organization with ID {request.Id} not found.");
            }

            var grpcOrganization = new GrpcOrganizationDetail
            {
                Id = organization.Id,
                Name = organization.Name,
                Description = organization.Description ?? string.Empty,
                ImageUrl = organization.ImageUrl ?? string.Empty,
                Status = organization.Status.ToString(),
                OrganizationType = organization.OrganizationType.Name,
                CreatedDate = Timestamp.FromDateTimeOffset(organization.CreatedDate),
                LastModifiedDate = organization.LastModifiedDate.HasValue
                        ? Timestamp.FromDateTimeOffset(organization.LastModifiedDate.Value)
                        : null
            };

            return grpcOrganization;
        }
    }
}