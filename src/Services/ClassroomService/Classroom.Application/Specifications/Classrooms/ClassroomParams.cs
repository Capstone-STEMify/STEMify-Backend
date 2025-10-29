using Classroom.Domain.Enums;
using Shared.SeedWork;

namespace Classroom.Application.Specifications.Classrooms
{
    public class ClassroomParams : PagingRequestParam
    {
        private string? _search;

        public string? Search
        {
            get => _search;
            set => _search = value?.ToLower().Trim();
        }
        public Guid? TeacherId { get; set; }
        public int? CurriculumId { get; set; }
        public string? StudentId { get; set; }
        public ClassroomStatus? Status { get; set; }
    }
}
