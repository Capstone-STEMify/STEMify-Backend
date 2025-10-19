using MediatR;
using Shared.Protos.Product;

namespace Product.Application.Features.Plans.Commands.UpdatePlan
{
    public class UpdatePlanCommand : IRequest<GrpcPlanModel>
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? AccessSupportDetail { get; set; }
        public int? CurriculumCount { get; set; }
        public int? MinStudentSeats { get; set; }
        public int? MaxStudentSeats { get; set; }
        public List<int>? CurriculumIds { get; set; }
    }
}
