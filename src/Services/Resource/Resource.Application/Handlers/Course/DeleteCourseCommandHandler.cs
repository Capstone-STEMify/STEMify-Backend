using Contracts.Abstractions.Persistence;
using MediatR;
using Resource.Application.Commands.Course;
using Resource.Infrastructure.Persistence;

namespace Resource.Application.Handlers.Course
{
    public class DeleteCourseCommandHandler : IRequestHandler<DeleteCourseCommand>
    {
        private readonly IUnitOfWork<ResourceDbContext> _unitOfWork;

        public DeleteCourseCommandHandler(IUnitOfWork<ResourceDbContext> unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(DeleteCourseCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var course = await _unitOfWork.Repository<Domain.Entities.Course, int>().GetByIdAsync(request.Id);
                if (course == null)
                    throw new KeyNotFoundException($"Course with ID {request.Id} not found.");

                await _unitOfWork.Repository<Domain.Entities.Course, int>().DeleteAsync(course);
                await _unitOfWork.CommitAsync();
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"An error occurred while deleting the course: {ex.Message}", ex);
            }
        }
    }
}
