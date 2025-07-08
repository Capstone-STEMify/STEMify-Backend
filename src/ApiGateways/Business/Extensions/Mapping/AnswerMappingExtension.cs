using Business.Models.Answer;
using Infrastructure.Abstractions.Paging;
using Shared.Protos.Resource;

namespace Business.Extensions.Mapping
{
    public static class AnswerMappingExtension
    {
        // Mapping from GRPC Response to Domain Model
        public static Models.Answer.AnswerResponse ToAnswerResponse(
            this Shared.Protos.Resource.AnswerResponse grpcAnswerModel
        )
        {
            if (grpcAnswerModel == null)
            {
                throw new ArgumentNullException(
                    nameof(grpcAnswerModel),
                    "GRPC Answer model cannot be null"
                );
            }
            return new Models.Answer.AnswerResponse
            {
                Id = grpcAnswerModel.Id,
                Content = grpcAnswerModel.Content,
                IsCorrect = grpcAnswerModel.IsCorrect,
                QuestionId = grpcAnswerModel.QuestionId,
            };
        }

        public static Models.Answer.AnswerResponse ToAnswerResponse(
            this Shared.Protos.Resource.AnswerDTO grpcAnswerModel
        )
        {
            if (grpcAnswerModel == null)
            {
                throw new ArgumentNullException(
                    nameof(grpcAnswerModel),
                    "GRPC Answer model cannot be null"
                );
            }
            return new Models.Answer.AnswerResponse
            {
                Id = grpcAnswerModel.Id,
                Content = grpcAnswerModel.Content,
                IsCorrect = grpcAnswerModel.IsCorrect,
                QuestionId = grpcAnswerModel.QuestionId,
            };
        }

        public static PageList<Models.Answer.AnswerResponse> ToPagedAnswerResponse(
            this PagedAnswerList grpcPagedAnswersResponse
        )
        {
            if (grpcPagedAnswersResponse == null)
            {
                throw new ArgumentNullException(
                    nameof(grpcPagedAnswersResponse),
                    "GRPC Paged Answers response cannot be null"
                );
            }
            var items = grpcPagedAnswersResponse.Answers.Select(c => c.ToAnswerResponse()).ToList();
            return new PageList<Models.Answer.AnswerResponse>(
                items,
                grpcPagedAnswersResponse.PageNumber,
                grpcPagedAnswersResponse.PageSize,
                grpcPagedAnswersResponse.TotalCount
            );
        }

        // Mapping from Request Model to GRPC request

        public static CreateAnswerRequest ToCreateAnswerRequest(
            this AnswerCreateRequest answerCreate
        )
        {
            if (answerCreate == null)
            {
                throw new ArgumentNullException(
                    nameof(answerCreate),
                    "Answer create request cannot be null"
                );
            }
            return new CreateAnswerRequest
            {
                Content = answerCreate.Content,
                IsCorrect = answerCreate.IsCorrect,
                QuestionId = answerCreate.QuestionId,
            };
        }

        public static QueryAnswersRequest ToGetAnswersRequest(this AnswerParams answerParams)
        {
            if (answerParams == null)
            {
                throw new ArgumentNullException(
                    nameof(answerParams),
                    "Answer parameters cannot be null"
                );
            }
            return new QueryAnswersRequest
            {
                PageNumber = answerParams.PageNumber,
                PageSize = answerParams.PageSize,
                Search = answerParams.Search ?? string.Empty,
                OrderBy = answerParams.OrderBy?.ToLower() ?? string.Empty,
                QuestionId = answerParams.QuestionId,
            };
        }

        public static UpdateAnswerRequest ToUpdateAnswerRequest(
            this AnswerUpdateRequest answerUpdate
        )
        {
            if (answerUpdate == null)
            {
                throw new ArgumentNullException(
                    nameof(answerUpdate),
                    "Answer update request cannot be null"
                );
            }
            return new UpdateAnswerRequest
            {
                Content = answerUpdate.Content,
                IsCorrect = answerUpdate.IsCorrect,
            };
        }
    }
}
