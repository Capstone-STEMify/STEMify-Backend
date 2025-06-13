using MediatR;
using Resource.Application.Commands.Course;
using Resource.Application.Common.Interfaces;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Course
{
    public class CreateCourseCommandHandler : IRequestHandler<CreateCourseCommand, CourseResponse>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public CreateCourseCommandHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CourseResponse> Handle(CreateCourseCommand request, CancellationToken cancellationToken)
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

                await _unitOfWork.Courses.AddAsync(course, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                var response = new CourseResponse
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

                response.SkillIds.AddRange(course.CourseSkills?.Select(x => x.SkillId.ToString()) ?? Enumerable.Empty<string>());
                response.CategoryIds.AddRange(course.CourseCategories?.Select(x => x.CategoryId.ToString()) ?? Enumerable.Empty<string>());
                response.StandardIds.AddRange(course.CourseStandards?.Select(x => x.StandardId.ToString()) ?? Enumerable.Empty<string>());
                response.AgeRangeIds.AddRange(course.CourseAgeRanges?.Select(x => x.AgeRangeId.ToString()) ?? Enumerable.Empty<string>());

                return response;
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"An error occurred while creating the course: {ex.Message}", ex);
            }
        }
    }
}
