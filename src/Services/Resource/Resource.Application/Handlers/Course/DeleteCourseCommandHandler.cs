using Contracts.Common.Interfaces;
using MediatR;
using Resource.Application.Commands.Course;
using Resource.Infrastructure.Persistence;

namespace Resource.Application.Handlers.Course
{
    public class DeleteCourseCommandHandler : IRequestHandler<DeleteCourseCommand>
    {
        private readonly IRepositoryBaseAsync<Domain.Entities.Course, int, ResourceDbContext> _repo;

        public DeleteCourseCommandHandler(IRepositoryBaseAsync<Domain.Entities.Course, int, ResourceDbContext> repo)
        {
            _repo = repo;
        }

        public async Task Handle(DeleteCourseCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var course = await _repo.GetByIdAsync(request.Id);
                if (course == null)
                    throw new KeyNotFoundException($"Course with ID {request.Id} not found.");

                await _repo.DeleteAsync(course);
                await _repo.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"An error occurred while deleting the course: {ex.Message}", ex);
            }
        }
    }
}
