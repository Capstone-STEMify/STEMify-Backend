using Contracts.Abstractions.Persistence;
using MediatR;
using Resource.Application.Queries.Course;
using Resource.Infrastructure.Persistence;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Course
{
    public class GetCourseByIdQueryHandler : IRequestHandler<GetCourseByIdQuery, CourseResponse>
    {
        private readonly IUnitOfWork<ResourceDbContext> _unitOfWork;

        public GetCourseByIdQueryHandler(IUnitOfWork<ResourceDbContext> unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CourseResponse> Handle(GetCourseByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var course = await _unitOfWork.Repository<Domain.Entities.Course, int>().GetByIdAsync(request.Id);
                if (course == null)
                    throw new KeyNotFoundException($"Course with ID {request.Id} not found.");

                return new CourseResponse()
                {
                    Id = course.Id,
                    Title = course.Title,
                    ImageUrl = course.ImageUrl,
                    Slug = course.Slug,
                    Description = course.Description,
                    NumberOfSection = course.NumberOfSection,
                    Duration = course.Duration,
                    Status = (CourseStatus)course.Status,
                    IsPublic = course.IsPublic,
                    CreatedByUserId = course.CreatedByUserId,
                    CreatedDate = course.CreatedDate.ToString("yyyy-MM-dd HH:mm:ss.fffffzzz"),
                    LastModifiedDate = course.LastModifiedDate.HasValue ? course.LastModifiedDate.Value.ToString("yyyy-MM-dd HH:mm:ss.fffffzzz") : null
                };
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"An error occurred while retrieving the course: {ex.Message}", ex);
            }
        }
    }
}
