using MediatR;
using Shared.Protos.Resource;

namespace Resource.Application.Queries.Question
{
    public class GetQuestionListQuery : IRequest<QuestionList>
    {
    }
}
