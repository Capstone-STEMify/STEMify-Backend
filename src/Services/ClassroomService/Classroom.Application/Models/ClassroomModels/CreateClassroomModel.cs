
using Microsoft.AspNetCore.Http;

namespace Classroom.Application.Models.ClassroomModels
{
    public class CreateClassroomModel
    {
        public string Name { get; set; } 
        public string Grade { get; set; } 
        public string? Description { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public Guid TeacherId { get; set; }
        public string? CoverImageUrl { get; set; }

    }
}
