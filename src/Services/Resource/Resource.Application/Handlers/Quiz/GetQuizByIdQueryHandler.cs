using MediatR;
using Resource.Application.Common.Interfaces;
using Resource.Application.Queries.Quiz;
using Resource.Application.Specifications.Quizzes;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Quiz
{
    public class GetQuizByIdQueryHandler : IRequestHandler<GetQuizByIdQuery, QuizResponse>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public GetQuizByIdQueryHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<QuizResponse> Handle(
            GetQuizByIdQuery request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var spec = new QuizByIdSpecification(request.Id);
                var quiz = await _unitOfWork.Quizzes.FirstOrDefaultAsync(spec, cancellationToken);

                if (quiz == null)
                    throw new KeyNotFoundException($"Quiz with ID {request.Id} not found.");

                var response = new QuizResponse
                {
                    Id = quiz.Id,
                    TotalMarks = quiz.TotalMarks,
                    PassingMarks = quiz.PassingMarks,
                    Duration = quiz.Duration,
                    Status = (QuizStatus)quiz.Status,
                    Title = quiz.Title,
                    CreatedByUserId = quiz.CreatedByUserId.ToString(),
                    SectionId = quiz.SectionId,
                    CreatedDate = Google.Protobuf.WellKnownTypes.Timestamp.FromDateTimeOffset(
                        quiz.CreatedDate
                    ),
                    LastModifiedDate =
                        quiz.LastModifiedDate != null
                            ? Google.Protobuf.WellKnownTypes.Timestamp.FromDateTimeOffset(
                                quiz.LastModifiedDate.Value
                            )
                            : null,
                };
                response.QuestionIds.AddRange(
                    quiz.Questions?.Select(x => x.Id) ?? Enumerable.Empty<int>()
                );

                return response;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while retrieving the quiz: {ex.Message}",
                    ex
                );
            }
        }
    }
}
