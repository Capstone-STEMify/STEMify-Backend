using MediatR;
using Resource.Application.Commands.Quiz;
using Resource.Application.Common.Interfaces;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Quiz
{
    public class CreateQuizCommandHandler : IRequestHandler<CreateQuizCommand, QuizResponse>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public CreateQuizCommandHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<QuizResponse> Handle(
            CreateQuizCommand request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var quiz = new Domain.Entities.Quiz
                {
                    Title = request.Title,
                    TotalMarks = request.TotalMarks,
                    PassingMarks = request.PassingMarks,
                    Duration = request.Duration,
                    Status = (Domain.Enums.QuizStatus)(int)request.Status,
                    CreatedByUserId = request.CreatedByUserId,
                    SectionId = request.SectionId,
                };

                await _unitOfWork.Quizzes.AddAsync(quiz, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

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

                return response;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while creating the quiz: {ex.Message}",
                    ex
                );
            }
        }
    }
}
