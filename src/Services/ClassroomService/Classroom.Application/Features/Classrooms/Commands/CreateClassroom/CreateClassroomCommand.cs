using Classroom.Application.Models.ClassroomModels;
using MediatR;

namespace Classroom.Application.Features.Classrooms.Commands.CreateClassroom
{
    public class CreateClassroomCommand : IRequest<ClassroomModel>
    {
        public string Name { get; set; } = string.Empty;
        public string Grade { get; set; } = string.Empty;
        public string ClassCode { get; set; } = string.Empty;
        public int CurriculumId { get; set; }
        public int OrganizationSubscriptionOrderId { get; set; }
        public string? Description { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public Guid TeacherId { get; set; }
        public string? CoverImageUrl { get; set; }
        public List<string> StudentIds { get; set; } = [];
    }
}
