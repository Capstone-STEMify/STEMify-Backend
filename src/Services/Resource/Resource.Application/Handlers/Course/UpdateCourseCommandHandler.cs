using MediatR;
using Resource.Application.Commands.Course;
using Resource.Application.Common.Interfaces;
using Shared.Helper;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Course
{
    public class UpdateCourseCommandHandler : IRequestHandler<UpdateCourseCommand, CourseResponse>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public UpdateCourseCommandHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CourseResponse> Handle(UpdateCourseCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var course = await _unitOfWork.Courses.FindByIdAsync(request.Id, cancellationToken);
                if (course == null) return null;

                course.Title = request.Title;
                course.ImageUrl = request.ImageUrl;
                course.Slug = request.Slug;
                course.Description = request.Description;
                course.NumberOfSection = request.NumberOfSection;
                course.Duration = request.Duration;
                course.Status = (Domain.Enums.CourseStatus)(int)request.Status;
                course.IsPublic = request.IsPublic;
                course.LastModifiedDate = TimezoneHelper.GetCurrentVietnamTime();

                await _unitOfWork.Courses.UpdateAsync(course, cancellationToken);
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
                throw new ApplicationException($"An error occurred while updating the course: {ex.Message}", ex);
            }
        }
    }
}
