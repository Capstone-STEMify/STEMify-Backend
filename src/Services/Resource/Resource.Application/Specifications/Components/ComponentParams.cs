using Shared.SeedWork;

namespace Resource.Application.Specifications.Components
{
    public class ComponentParams : PagingRequestParam
    {
        private string? _search;

        public string? Search
        {
            get => _search;
            set => _search = value?.ToLower().Trim();
        }
        public int? KitId { get; set; }
        public bool? IsMainComponent { get; set; }
    }
}
