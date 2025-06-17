using Shared.SeedWork;

namespace Business.Models.Enrollment
{
    public class EnrollmentParams : PagingRequestParam
    {
        private string? _search;

        public string? Search
        {
            get => _search;
            set => _search = value?.ToLower().Trim();
        }
        public string? StudentId { get; set; }
        public EnrollmentStatus? Status { get; set; }
    }

    public enum EnrollmentStatus
    {
        Active, // Currently enrolled
        Pending, // Waiting for approval
        Withdrawn, // Student left the class
    }
}
