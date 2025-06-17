using Shared.SeedWork;

namespace Business.Models.Skill
{
    public class SkillParams : PagingRequestParam
    {
        private string? _search;

        public string? Search
        {
            get => _search;
            set => _search = value?.ToLower().Trim();
        }
    }
}
