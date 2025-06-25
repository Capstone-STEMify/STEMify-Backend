using Contracts.Abstractions.Paging;
using Shared.Protos.Resource;

namespace Resource.Application.Extensions.Mapping
{
    public static class QuestionMappingExtension
    {
        // Map Domain QuestionResponse to gRPC QuestionResponse
        public static Shared.Protos.Resource.QuestionResponse ToGrpcQuestionResponse(
            this Resource.Application.Models.Question.QuestionResponse model
        )
        {
            var grpcQuestion = new Shared.Protos.Resource.QuestionResponse
            {
                Id = model.Id,
                QuestionType = (Shared.Protos.Resource.QuestionType)model.QuestionType,
                Content = model.Content ?? string.Empty,
                QuizId = model.QuizId,
                OrderIndex = model.OrderIndex,
            };

            if (model.Answers != null)
            {
                grpcQuestion.Answers.AddRange(model.Answers.Select(a => a.ToGrpcAnswerDTO()));
            }

            return grpcQuestion;
        }

        // Map a page of Domain QuestionResponse to gRPC PagedQuestionList
        public static PagedQuestionList ToGrpcPagedQuestionList<T>(
            this IPageList<T> paged,
            Func<T, Shared.Protos.Resource.QuestionResponse> mapper
        )
            where T : class
        {
            var response = new PagedQuestionList
            {
                TotalCount = paged.TotalCount,
                PageNumber = paged.PageNumber,
                PageSize = paged.PageSize,
                TotalPages = paged.TotalPages,
            };

            response.Questions.AddRange(paged.Items.Select(mapper));
            return response;
        }
    }
}
