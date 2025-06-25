using MediatR;
using Shared.Protos.Resource;

namespace Resource.Application.Queries.Question
{
    public class QueryQuestionsQuery : IRequest<PagedQuestionList>
    {
        public string Search { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public string OrderBy { get; set; }
        public int? QuizId { get; set; }
    }
}
