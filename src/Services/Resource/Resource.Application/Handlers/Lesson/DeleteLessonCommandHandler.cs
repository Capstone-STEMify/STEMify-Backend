using MediatR;
using Resource.Application.Commands.Lesson;
using Resource.Application.Common.Interfaces;

namespace Resource.Application.Handlers.Lesson
{
    public class DeleteLessonCommandHandler : IRequestHandler<DeleteLessonCommand>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public DeleteLessonCommandHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(DeleteLessonCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var lesson = await _unitOfWork.Lessons.FindByIdAsync(request.Id, cancellationToken);
                if (lesson == null)
                    throw new KeyNotFoundException($"Lesson with ID {request.Id} not found.");

                await _unitOfWork.Lessons.DeleteAsync(lesson, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while deleting the lesson: {ex.Message}",
                    ex
                );
            }
        }
    }
}
