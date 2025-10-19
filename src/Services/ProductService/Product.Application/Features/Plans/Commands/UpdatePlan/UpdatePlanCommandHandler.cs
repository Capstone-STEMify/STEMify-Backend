using Google.Protobuf.WellKnownTypes;
using MediatR;
using Product.Application.Common.Interfaces;
using Product.Domain.Entities;
using Shared.Protos.Product;

namespace Product.Application.Features.Plans.Commands.UpdatePlan
{
    public class UpdatePlanCommandHandler : IRequestHandler<UpdatePlanCommand, GrpcPlanModel>
    {
        private readonly IProductUnitOfWork _unitOfWork;

        public UpdatePlanCommandHandler(IProductUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<GrpcPlanModel> Handle(
            UpdatePlanCommand request,
            CancellationToken cancellationToken
        )
        {
            var plan = await _unitOfWork.Plans.FindByIdAsync(request.Id, cancellationToken);
            if (plan == null)
                throw new KeyNotFoundException($"Plan with ID {request.Id} not found.");

            if (!string.IsNullOrEmpty(request.Name))
                plan.Name = request.Name;
            if (!string.IsNullOrEmpty(request.Description))
                plan.Description = request.Description;
            if (!string.IsNullOrEmpty(request.AccessSupportDetail))
                plan.AccessSupportDetail = request.AccessSupportDetail;
            if (request.CurriculumCount.HasValue)
                plan.CurriculumCount = request.CurriculumCount.Value;
            if (request.MinStudentSeats.HasValue)
                plan.MinStudentSeats = request.MinStudentSeats.Value;
            if (request.MaxStudentSeats.HasValue)
                plan.MaxStudentSeats = request.MaxStudentSeats.Value;

            if (request.CurriculumIds != null)
            {
                var newIds = request.CurriculumIds.Distinct().Where(id => id > 0).ToList();

                var existing = (await _unitOfWork.PlanCurriculums.FindAsync(
                    pc => pc.PlanId == plan.Id,
                    cancellationToken))?.ToList() ?? new List<PlanCurriculum>();

                var existingIds = existing.Select(pc => pc.CurriculumId).ToList();

                var toRemove = existing.Where(pc => !newIds.Contains(pc.CurriculumId)).ToList();

                var idsToAdd = newIds.Except(existingIds).ToList();

                if (toRemove.Any())
                {
                    await _unitOfWork.PlanCurriculums.DeleteRangeAsync(toRemove, cancellationToken);
                }

                if (idsToAdd.Any())
                {
                    var toAdd = idsToAdd.Select(id => new PlanCurriculum
                    {
                        PlanId = plan.Id,
                        CurriculumId = id
                    }).ToList();

                    await _unitOfWork.PlanCurriculums.AddRangeAsync(toAdd, cancellationToken);
                }
            }

            await _unitOfWork.Plans.UpdateAsync(plan, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var responseCurriculumIds = request.CurriculumIds != null
                ? request.CurriculumIds
                : (plan.PlanCurriculums?.Select(pc => pc.CurriculumId).ToList() ?? new List<int>());

            var response = new GrpcPlanModel()
            {
                Id = plan.Id,
                Name = plan.Name,
                Description = plan.Description ?? string.Empty,
                AccessSupportDetail = plan.AccessSupportDetail ?? string.Empty,
                CurriculumCount = plan.CurriculumCount,
                MinStudentSeats = plan.MinStudentSeats,
                MaxStudentSeats = plan.MaxStudentSeats,
                CreatedDate = Timestamp.FromDateTimeOffset(
                    plan.CreatedDate
                ),
                LastModifiedDate =
                    plan.LastModifiedDate != null
                        ? Timestamp.FromDateTimeOffset(
                            plan.LastModifiedDate.Value
                        )
                        : null,
                CurriculumIds = { responseCurriculumIds }
            };

            return response;
        }
    }
}