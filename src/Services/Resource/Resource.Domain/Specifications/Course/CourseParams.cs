using Resource.Domain.Enums;
using Shared.SeedWork;

namespace Resource.Domain.Specifications.Course
{
    public class CourseParams : PagingRequestParam
    {
        private string _search = string.Empty;
        public string Search
        {
            get => _search;
            set => _search = value?.ToLower() ?? string.Empty;
        }
        public string? CreatedByUserId { get; set; }
        public string? Status { get; set; }
        public bool? IsPublic { get; set; }
    }
}