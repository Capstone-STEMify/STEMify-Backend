using Contracts.Abstractions.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Resource.Application.Common.Interfaces;
using Resource.Application.Queries.Course;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Course
{
    public class GetCourseListQueryHandler : IRequestHandler<GetCourseListQuery, CourseList>
    {
                private readonly IResourceUnitOfWork _unitOfWork;

        public GetCourseListQueryHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CourseList> Handle(GetCourseListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var courses = await _unitOfWork.Courses.GetAllAsync(cancellationToken: cancellationToken);

                var list = new CourseList();
                list.Courses.AddRange(courses.Select(course => new CourseResponse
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
                }));

                return list;
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"An error occurred while retrieving the course list: {ex.Message}", ex);
            }
        }
    }
}
