using Business.Models.Quiz;
using Infrastructure.Abstractions.Paging;
using Shared.Protos.Resource;

namespace Business.Extensions.Mapping
{
    public static class QuizMappingExtension
    {
        // Mapping from GRPC Response to Domain Model
        public static Models.Quiz.QuizResponse ToQuizResponse(
            this Shared.Protos.Resource.QuizResponse grpcQuizModel
        )
        {
            if (grpcQuizModel == null)
            {
                throw new ArgumentNullException(
                    nameof(grpcQuizModel),
                    "GRPC Quiz model cannot be null"
                );
            }
            return new Models.Quiz.QuizResponse
            {
                Id = grpcQuizModel.Id,
                Title = grpcQuizModel.Title,
                TotalMarks = grpcQuizModel.TotalMarks,
                PassingMarks = grpcQuizModel.PassingMarks,
                Duration = grpcQuizModel.Duration,
                Status = grpcQuizModel.Status.ToString(),
                SectionId = grpcQuizModel.SectionId,
                CreatedByUserId = grpcQuizModel.CreatedByUserId,
                CreatedDate = grpcQuizModel.CreatedDate.ToDateTimeOffset(),
                LastModifiedDate = grpcQuizModel.LastModifiedDate.ToDateTimeOffset(),
            };
        }

        public static PageList<Models.Quiz.QuizResponse> ToPagedQuizResponse(
            this PagedQuizList grpcPagedQuizzesResponse
        )
        {
            if (grpcPagedQuizzesResponse == null)
            {
                throw new ArgumentNullException(
                    nameof(grpcPagedQuizzesResponse),
                    "GRPC Paged Quizzes response cannot be null"
                );
            }
            var items = grpcPagedQuizzesResponse.Quizzes.Select(c => c.ToQuizResponse()).ToList();
            return new PageList<Models.Quiz.QuizResponse>(
                items,
                grpcPagedQuizzesResponse.PageNumber,
                grpcPagedQuizzesResponse.PageSize,
                grpcPagedQuizzesResponse.TotalCount
            );
        }

        // Mapping from Request Model to GRPC request

        public static CreateQuizRequest ToCreateQuizRequest(this QuizCreateRequest quizCreate)
        {
            if (quizCreate == null)
            {
                throw new ArgumentNullException(
                    nameof(quizCreate),
                    "Quiz create request cannot be null"
                );
            }
            return new CreateQuizRequest
            {
                Title = quizCreate.Title,
                TotalMarks = quizCreate.TotalMarks,
                PassingMarks = quizCreate.PassingMarks,
                SectionId = quizCreate.SectionId,
                CreatedByUserId = quizCreate.CreatedByUserId,
                Duration = quizCreate.Duration,
            };
        }

        public static QueryQuizzesRequest ToGetQuizzesRequest(this QuizParams quizParams)
        {
            if (quizParams == null)
            {
                throw new ArgumentNullException(
                    nameof(quizParams),
                    "Quiz parameters cannot be null"
                );
            }
            return new QueryQuizzesRequest
            {
                PageNumber = quizParams.PageNumber,
                PageSize = quizParams.PageSize,
                Search = quizParams.Search ?? string.Empty,
                OrderBy = quizParams.OrderBy?.ToLower() ?? string.Empty,
                SectionId = quizParams.SectionId,
                Status = quizParams.Status?.ToString() ?? string.Empty,
            };
        }

        public static UpdateQuizRequest ToUpdateQuizRequest(this QuizUpdateRequest quizUpdate)
        {
            if (quizUpdate == null)
            {
                throw new ArgumentNullException(
                    nameof(quizUpdate),
                    "Quiz update request cannot be null"
                );
            }
            return new UpdateQuizRequest
            {
                Title = quizUpdate.Title,
                TotalMarks = quizUpdate.TotalMarks,
                PassingMarks = quizUpdate.PassingMarks,
                Duration = quizUpdate.Duration,
                Status = (Shared.Protos.Resource.QuizStatus)quizUpdate.Status,
            };
        }
    }
}
