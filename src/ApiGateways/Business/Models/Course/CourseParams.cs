using Shared.Enums;

namespace Business.Models.Course
{
    public class CourseParams
    {
        private string? _search;

        public string? Search
        {
            get => _search;
            set => _search = value?.ToLower().Trim();
        }
        public CourseStatus? Status { get; set; }
        public string? CreatedByUserId { get; set; }
        public bool? IsPublic { get; set; }
    }
}
