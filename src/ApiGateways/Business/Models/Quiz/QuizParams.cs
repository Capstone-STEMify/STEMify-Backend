using Shared.Enums;
using Shared.SeedWork;

namespace Business.Models.Quiz
{
    public class QuizParams : PagingRequestParam
    {
        private string? _search;

        public string? Search
        {
            get => _search;
            set => _search = value?.ToLower().Trim();
        }
        public QuizStatus? Status { get; set; }
        public int? SectionId { get; set; }
    }
}
