using Contracts.Common.Interfaces;
using MediatR;
using Resource.Application.Queries.Course;
using Resource.Domain.Specifications.Course;
using Resource.Infrastructure.Persistence;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Course
{
    public class QueryCoursesQueryHandler : IRequestHandler<QueryCoursesQuery, CourseList>
    {
        private readonly IUnitOfWork<ResourceDbContext> _unitOfWork;

        public QueryCoursesQueryHandler(IUnitOfWork<ResourceDbContext> unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CourseList> Handle(QueryCoursesQuery request, CancellationToken cancellationToken)
        {
            var param = new CourseParams
            {
                Search = request.Request.Search,
                OrderBy = request.Request.OrderBy,
                PageNumber = request.Request.PageNumber > 0 ? request.Request.PageNumber : 1,
                PageSize = request.Request.PageSize > 0 ? request.Request.PageSize : 10,
                CreatedByUserId = request.Request.CreatedByUserId,
                Status = request.Request.Status,
                IsPublic = request.Request.IsPublic
            };

            var spec = new CourseSpecification(param);
            var courses = await _unitOfWork.Repository<Domain.Entities.Course, int>().GetEntitiesWithSpecAsync(spec);

            var list = new CourseList();
            list.Courses.AddRange(courses.Select(course => new Shared.Protos.Resource.Course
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
                CreatedByUserId = course.CreatedByUserId
            }));

            return await Task.FromResult(list);
        }
    }
}