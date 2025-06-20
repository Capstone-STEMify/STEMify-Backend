using Shared.Enums;
using Shared.SeedWork;

namespace Business.Models.Content
{
    public class ContentParams : PagingRequestParam
    {
        private string? _search;

        public string? Search
        {
            get => _search;
            set => _search = value?.ToLower().Trim();
        }
        public ContentStatus? Status { get; set; }
        public ContentType? ContentType { get; set; }
        public int? SectionId { get; set; }
    }
}
