using Resource.Domain.Enums;
using Shared.SeedWork;

namespace Resource.Application.Specifications.Quizzes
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
        public string? CreatedByUserId { get; set; }
        public int? SectionId { get; set; }
    }
}
