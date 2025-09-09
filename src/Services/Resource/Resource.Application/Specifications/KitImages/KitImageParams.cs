using Shared.SeedWork;

namespace Resource.Application.Specifications.KitImages
{
    public class KitImageParams : PagingRequestParam
    {
        private string? _search;

        public string? Search
        {
            get => _search;
            set => _search = value?.ToLower().Trim();
        }
        public int? KitId { get; set; }
    }
}
