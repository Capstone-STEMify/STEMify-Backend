using Shared.SeedWork;

namespace Classroom.Application.Specifications.ClassroomResources
{
    public class ClassroomResourceParams : PagingRequestParam
    {
        private string? _search;

        public string? Search
        {
            get => _search;
            set => _search = value?.ToLower().Trim();
        }
        public int? ClassroomId { get; set; }
    }
}
