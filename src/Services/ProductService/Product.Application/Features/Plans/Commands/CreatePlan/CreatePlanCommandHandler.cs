using Google.Protobuf.WellKnownTypes;
using MediatR;
using Product.Application.Common.Interfaces;
using Product.Domain.Entities;
using Shared.Protos.Product;

namespace Product.Application.Features.Plans.Commands.CreatePlan
{
    public class CreatePlanCommandHandler : IRequestHandler<CreatePlanCommand, GrpcPlanModel>
    {
        private readonly IProductUnitOfWork _unitOfWork;

        public CreatePlanCommandHandler(IProductUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<GrpcPlanModel> Handle(CreatePlanCommand request, CancellationToken cancellationToken)
        {
            var plan = new Plan
            {
                Name = request.Name,
                Description = request.Description,
                AccessSupportDetail = request.AccessSupportDetail,
                CurriculumCount = request.CurriculumCount,
                MinStudentSeats = request.MinStudentSeats,
                MaxStudentSeats = request.MaxStudentSeats,
            };

            if (request.CurriculumIds != null && request.CurriculumIds.Count > 0)
            {
                plan.PlanCurriculums = request.CurriculumIds
                    .Where(id => id > 0)
                    .Select(id => new PlanCurriculum
                    {
                        CurriculumId = id
                    })
                    .ToList();
            }

            await _unitOfWork.Plans.AddAsync(plan, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var response = new GrpcPlanModel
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
            };

            return response;
        }
    }
}