using Contracts.Abstractions.Persistence;
using MediatR;
using Resource.Application.Queries.Course;
using Resource.Infrastructure.Persistence;

namespace Resource.Application.Handlers.Course
{
    public class GetCourseByIdQueryHandler : IRequestHandler<GetCourseByIdQuery, Shared.Protos.Resource.Course>
    {
        private readonly IUnitOfWork<ResourceDbContext> _unitOfWork;

        public GetCourseByIdQueryHandler(IUnitOfWork<ResourceDbContext> unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Shared.Protos.Resource.Course> Handle(GetCourseByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var course = await _unitOfWork.Repository<Domain.Entities.Course, int>().GetByIdAsync(request.Id);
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
