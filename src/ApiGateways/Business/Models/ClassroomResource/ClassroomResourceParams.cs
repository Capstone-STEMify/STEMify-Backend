using Shared.SeedWork;

namespace Business.Models.ClassroomResource
{
    public class ClassroomResourceParams : PagingRequestParam
    {
        private string? _search;

        public string? Search
        {
            get => _search;
            set => _search = value?.ToLower().Trim();
        }
    }
}
