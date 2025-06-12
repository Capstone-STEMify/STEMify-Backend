using Contracts.Abstractions.Persistence;
using MediatR;
using Resource.Application.Commands.Course;
using Resource.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resource.Application.Handlers.Course
{
    public class UpdateCourseCommandHandler : IRequestHandler<UpdateCourseCommand, Shared.Protos.Resource.Course>
    {
        private readonly IUnitOfWork<ResourceDbContext> _unitOfWork;

        public UpdateCourseCommandHandler(IUnitOfWork<ResourceDbContext> unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Shared.Protos.Resource.Course> Handle(UpdateCourseCommand request, CancellationToken cancellationToken)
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
                course.LastModifiedDate = DateTime.UtcNow;

                await _unitOfWork.Repository<Domain.Entities.Course, int>().UpdateAsync(course);
                await _unitOfWork.CommitAsync();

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
                throw new ApplicationException($"An error occurred while updating the course: {ex.Message}", ex);
            }
        }
    }
}
