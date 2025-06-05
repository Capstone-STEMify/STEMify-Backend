using Contracts.Common.Interfaces;
using MediatR;
using Resource.Application.Commands.Course;
using Resource.Infrastructure.Persistence;

namespace Resource.Application.Handlers.Course
{
    public class CreateCourseCommandHandler : IRequestHandler<CreateCourseCommand, Shared.Protos.Resource.Course>
    {
        private readonly IRepositoryBaseAsync<Domain.Entities.Course, int, ResourceDbContext> _repo;

        public CreateCourseCommandHandler(IRepositoryBaseAsync<Domain.Entities.Course, int, ResourceDbContext> repo)
        {
            _repo = repo;
        }

        public async Task<Shared.Protos.Resource.Course> Handle(CreateCourseCommand request, CancellationToken cancellationToken)
        {
            try
            {

                var course = new Domain.Entities.Course
                {
                    Title = request.Title,
                    ImageUrl = request.ImageUrl,
                    Slug = request.Slug,
                    Description = request.Description,
                    NumberOfSection = request.NumberOfSection,
                    Duration = request.Duration,
                    Status = (Domain.Enums.CourseStatus)(int)request.Status,
                    IsPublic = request.IsPublic,
                    CreatedByUserId = request.CreatedByUserId,
                };

                await _repo.CreateAsync(course);
                await _repo.SaveChangesAsync();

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
                throw new ApplicationException($"An error occurred while creating the course: {ex.Message}", ex);
            }
        }
    }
}
