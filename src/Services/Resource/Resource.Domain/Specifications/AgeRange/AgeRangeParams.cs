using Shared.SeedWork;

namespace Resource.Domain.Specifications.AgeRange
{
    public class AgeRangeParams : PagingRequestParam
    {
        private string _search = string.Empty;
        public string Search
        {
            get => _search;
            set => _search = value?.ToLower() ?? string.Empty;
        }

        public int? Age { get; set; }
    }
}