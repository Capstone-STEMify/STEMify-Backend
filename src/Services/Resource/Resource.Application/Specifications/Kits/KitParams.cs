using Shared.SeedWork;

namespace Resource.Application.Specifications.Kits
{
    public class KitParams : PagingRequestParam
    {
        private string? _search;

        public string? Search
        {
            get => _search;
            set => _search = value?.ToLower().Trim();
        }
    }
}
