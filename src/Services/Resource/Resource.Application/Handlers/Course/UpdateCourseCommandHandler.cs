using Contracts.Abstractions.Persistence;
using MediatR;
using Resource.Application.Commands.Course;
using Resource.Infrastructure.Persistence;
using Shared.Helper;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Course
{
    public class UpdateCourseCommandHandler : IRequestHandler<UpdateCourseCommand, CourseResponse>
    {
        private readonly IUnitOfWork<ResourceDbContext> _unitOfWork;

        public UpdateCourseCommandHandler(IUnitOfWork<ResourceDbContext> unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CourseResponse> Handle(UpdateCourseCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var course = await _unitOfWork.Repository<Domain.Entities.Course, int>().GetByIdAsync(request.Id);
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

                await _unitOfWork.Repository<Domain.Entities.Course, int>().UpdateAsync(course);
                await _unitOfWork.CommitAsync();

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
                throw new ApplicationException($"An error occurred while updating the course: {ex.Message}", ex);
            }
        }
    }
}
