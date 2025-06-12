using Contracts.Abstractions.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Resource.Application.Queries.Course;
using Resource.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resource.Application.Handlers.Course
{
    public class GetCourseListQueryHandler : IRequestHandler<GetCourseListQuery, List<Shared.Protos.Resource.Course>>
    {
        private readonly IUnitOfWork<ResourceDbContext> _unitOfWork;

        public GetCourseListQueryHandler(IUnitOfWork<ResourceDbContext> unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<Shared.Protos.Resource.Course>> Handle(GetCourseListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var courses = await _unitOfWork.Repository<Domain.Entities.Course, int>()
                    .FindAll()
                    .ToListAsync(cancellationToken);
                return courses.Select(course => new Shared.Protos.Resource.Course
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
                }).ToList();
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"An error occurred while retrieving the course list: {ex.Message}", ex);
            }
        }
    }
}
