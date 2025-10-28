using MediatR;
using Resource.Domain.Enums;
using Shared.Protos.Resource;

namespace Resource.Application.Commands.Assignment
{
    public class UpdateAssignmentsCommand : IRequest<GrpcAssignmentModel>
    {
        public int Id { get; set; }
        public int? SectionId { get; set; }
        public decimal? PassingScore { get; set; }
        public int? DurationDays { get; set; }
        public List<UpdateAssignmentQuestionModel> AssignmentQuestions { get; set; } = [];
    }

    public class UpdateAssignmentQuestionModel
    {
        public int? Id { get; set; }
        public AssignmentQuestionType AssignmentQuestionType { get; set; }
        public string Content { get; set; } = string.Empty;
        public int OrderIndex { get; set; }
        public decimal Points { get; set; }
    }
}
