using Business.Models.Question;
using Infrastructure.Abstractions.Paging;
using Shared.Protos.Resource;

namespace Business.Extensions.Mapping
{
    public static class QuestionMappingExtension
    {
        // Mapping from GRPC Response to Domain Model
        public static Models.Question.QuestionResponse ToQuestionResponse(
            this Shared.Protos.Resource.QuestionResponse grpcQuestionModel
        )
        {
            if (grpcQuestionModel == null)
            {
                throw new ArgumentNullException(
                    nameof(grpcQuestionModel),
                    "GRPC Question model cannot be null"
                );
            }
            return new Models.Question.QuestionResponse
            {
                Id = grpcQuestionModel.Id,
                OrderIndex = grpcQuestionModel.OrderIndex,
                QuestionType = grpcQuestionModel.QuestionType.ToString(),
                Content = grpcQuestionModel.Content,
                QuizId = grpcQuestionModel.QuizId,
                Answers = grpcQuestionModel.Answers.Select(a => a.ToAnswerResponse()).ToList(),
            };
        }

        public static PageList<Models.Question.QuestionResponse> ToPagedQuestionResponse(
            this PagedQuestionList grpcPagedQuestionsResponse
        )
        {
            if (grpcPagedQuestionsResponse == null)
            {
                throw new ArgumentNullException(
                    nameof(grpcPagedQuestionsResponse),
                    "GRPC Paged Questions response cannot be null"
                );
            }
            var items = grpcPagedQuestionsResponse
                .Questions.Select(c => c.ToQuestionResponse())
                .ToList();
            return new PageList<Models.Question.QuestionResponse>(
                items,
                grpcPagedQuestionsResponse.PageNumber,
                grpcPagedQuestionsResponse.PageSize,
                grpcPagedQuestionsResponse.TotalCount
            );
        }

        // Mapping from Request Model to GRPC request

        public static CreateQuestionRequest ToCreateQuestionRequest(
            this QuestionCreateRequest questionCreate
        )
        {
            if (questionCreate == null)
            {
                throw new ArgumentNullException(
                    nameof(questionCreate),
                    "Question create request cannot be null"
                );
            }
            return new CreateQuestionRequest
            {
                QuestionType = (Shared.Protos.Resource.QuestionType)questionCreate.QuestionType,
                OrderIndex = questionCreate.OrderIndex,
                Content = questionCreate.Content,
                QuizId = questionCreate.QuizId,
            };
        }

        public static QueryQuestionsRequest ToGetQuestionsRequest(
            this QuestionParams questionParams
        )
        {
            if (questionParams == null)
            {
                throw new ArgumentNullException(
                    nameof(questionParams),
                    "Question parameters cannot be null"
                );
            }
            return new QueryQuestionsRequest
            {
                PageNumber = questionParams.PageNumber,
                PageSize = questionParams.PageSize,
                Search = questionParams.Search ?? string.Empty,
                OrderBy = questionParams.OrderBy?.ToLower() ?? string.Empty,
                QuizId = questionParams.QuizId,
            };
        }

        public static UpdateQuestionRequest ToUpdateQuestionRequest(
            this QuestionUpdateRequest questionUpdate
        )
        {
            if (questionUpdate == null)
            {
                throw new ArgumentNullException(
                    nameof(questionUpdate),
                    "Question update request cannot be null"
                );
            }
            return new UpdateQuestionRequest
            {
                QuestionType = (Shared.Protos.Resource.QuestionType)questionUpdate.QuestionType,
                Content = questionUpdate.Content,
                OrderIndex = questionUpdate.OrderIndex,
            };
        }
    }
}
