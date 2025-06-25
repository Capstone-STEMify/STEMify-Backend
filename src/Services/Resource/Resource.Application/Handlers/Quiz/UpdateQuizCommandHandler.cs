using MediatR;
using Resource.Application.Commands.Quiz;
using Resource.Application.Common.Interfaces;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Quiz
{
    public class UpdateQuizCommandHandler : IRequestHandler<UpdateQuizCommand, QuizResponse>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public UpdateQuizCommandHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<QuizResponse> Handle(
            UpdateQuizCommand request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var quiz = await _unitOfWork.Quizzes.FindByIdAsync(request.Id, cancellationToken);
                if (quiz == null)
                    return null;

                quiz.TotalMarks = request.TotalMarks;
                quiz.PassingMarks = request.PassingMarks;
                quiz.Duration = request.Duration;
                quiz.Status = (Domain.Enums.QuizStatus)(int)request.Status;
                quiz.Title = request.Title;
                quiz.LastModifiedDate = DateTimeOffset.UtcNow;

                await _unitOfWork.Quizzes.UpdateAsync(quiz, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                var response = new QuizResponse
                {
                    Id = quiz.Id,
                    TotalMarks = quiz.TotalMarks,
                    PassingMarks = quiz.PassingMarks,
                    Duration = quiz.Duration,
                    Status = (QuizStatus)quiz.Status,
                    Title = quiz.Title,
                    SectionId = quiz.SectionId,
                    CreatedByUserId = quiz.CreatedByUserId.ToString(),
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
                    $"An error occurred while updating the quiz: {ex.Message}",
                    ex
                );
            }
        }
    }
}
