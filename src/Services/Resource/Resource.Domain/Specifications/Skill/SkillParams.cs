using Shared.SeedWork;

namespace Resource.Domain.Specifications.Skill
{
    public class SkillParams : PagingRequestParam
    {
        private string _search = string.Empty;
        public string Search
        {
            get => _search;
            set => _search = value?.ToLower() ?? string.Empty;
        }
    }
}