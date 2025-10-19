using Google.Protobuf.WellKnownTypes;
using MediatR;
using Product.Application.Common.Interfaces;
using Product.Application.Specifications;
using Shared.Protos.Product;

namespace Product.Application.Features.Plans.Queries.GetPlanById
{
    public class GetPlanByIdQueryHandler
        : IRequestHandler<GetPlanByIdQuery, GrpcPlanModel>
    {
        private readonly IProductUnitOfWork _unitOfWork;

        public GetPlanByIdQueryHandler(IProductUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<GrpcPlanModel> Handle(
            GetPlanByIdQuery request,
            CancellationToken cancellationToken
        )
        {
            var spec = new PlanByIdSpecification(request.Id);
            var plan = await _unitOfWork.Plans.FirstOrDefaultAsync(
                spec,
                cancellationToken
            );

            if (plan == null)
                throw new KeyNotFoundException($"Plan with ID {request.Id} not found.");

            var response = new GrpcPlanModel
            {
                Id = plan.Id,
                Name = plan.Name ?? string.Empty,
                Description = plan.Description ?? string.Empty,
                AccessSupportDetail = plan.AccessSupportDetail ?? string.Empty,
                CurriculumCount = plan.CurriculumCount,
                MinStudentSeats = plan.MinStudentSeats,
                MaxStudentSeats = plan.MaxStudentSeats,
                CreatedDate = Timestamp.FromDateTimeOffset(plan.CreatedDate),
                LastModifiedDate = plan.LastModifiedDate != null
                    ? Timestamp.FromDateTimeOffset(plan.LastModifiedDate.Value)
                    : null,
                CurriculumIds = { plan.PlanCurriculums?.Select(pc => pc.CurriculumId) ?? Enumerable.Empty<int>() }
            };

            return response;
        }
    }
}