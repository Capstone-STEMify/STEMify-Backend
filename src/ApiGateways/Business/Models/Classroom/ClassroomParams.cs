using Shared.SeedWork;

namespace Business.Models.Classroom
{
    public class ClassroomParams : PagingRequestParam
    {
        private string? _search;

        public string? Search
        {
            get => _search;
            set => _search = value?.ToLower().Trim();
        }
        public string? TeacherId { get; set; }
        public ClassroomStatus? Status { get; set; }
        public int? CourseId { get; set; }
    }

    public enum ClassroomStatus
    {
        Active,
        Inactive,
        Archived,
        Deleted, // soft delete
    }
}
