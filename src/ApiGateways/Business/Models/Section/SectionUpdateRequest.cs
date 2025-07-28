using Shared.Enums;

namespace Business.Models.Section
{
    public class SectionUpdateRequest
    {
        public string? Description { get; set; }
        public int? Duration { get; set; }
        public int? OrderIndex { get; set; }
        public SectionStatus? Status { get; set; }
    }
}
