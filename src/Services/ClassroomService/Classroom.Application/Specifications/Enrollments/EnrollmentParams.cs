using Classroom.Domain.Enums;
using Shared.Enums;
using Shared.SeedWork;

namespace Classroom.Application.Specifications.Enrollments
{
    public class EnrollmentParams : PagingRequestParam
    {
        private string? _search;

        public string? Search
        {
            get => _search;
            set => _search = value?.ToLower().Trim();
        }
        public Guid? StudentId { get; set; }
        public int? CourseId { get; set; }
        public EnrollmentStatus? Status { get; set; }
    }
}
