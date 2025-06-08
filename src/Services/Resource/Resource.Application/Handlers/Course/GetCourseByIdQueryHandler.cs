using Contracts.Common.Interfaces;
using MediatR;
using Resource.Application.Queries.Course;
using Resource.Infrastructure.Persistence;

namespace Resource.Application.Handlers.Course
{
    public class GetCourseByIdQueryHandler : IRequestHandler<GetCourseByIdQuery, Shared.Protos.Resource.Course>
    {
        private readonly IRepositoryBaseAsync<Domain.Entities.Course, int, ResourceDbContext> _repo;

        public GetCourseByIdQueryHandler(IRepositoryBaseAsync<Domain.Entities.Course, int, ResourceDbContext> repo)
        {
            _repo = repo;
        }

        public async Task<Shared.Protos.Resource.Course> Handle(GetCourseByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var course = await _repo.GetByIdAsync(request.Id);
                if (course == null)
                    throw new KeyNotFoundException($"Course with ID {request.Id} not found.");

                return new Shared.Protos.Resource.Course()
                {
                    Id = course.Id,
                    Title = course.Title,
                    ImageUrl = course.ImageUrl,
                    Slug = course.Slug,
                    Description = course.Description,
                    NumberOfSection = course.NumberOfSection,
                    Duration = course.Duration,
                    Status = (Shared.Protos.Resource.CourseStatus)course.Status,
                    IsPublic = course.IsPublic,
                    CreatedByUserId = course.CreatedByUserId
                };
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"An error occurred while retrieving the course: {ex.Message}", ex);
            }
        }
    }
}
