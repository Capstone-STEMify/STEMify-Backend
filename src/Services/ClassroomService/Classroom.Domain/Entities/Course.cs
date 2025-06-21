using Contracts.Domains;
using Shared.Enums;

namespace Classroom.Domain.Entities
{
    public class Course : EntityBase<int>
    {
        public string Title { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public string Slug { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Duration { get; set; } = 0;
        public string AgeRangeLabel { get; set; } = string.Empty;
        public CourseStatus Status { get; set; } = CourseStatus.Published;

        // navigation properties
        public virtual ICollection<ClassroomResource> ClassroomResources { get; set; } = [];

    }
}
