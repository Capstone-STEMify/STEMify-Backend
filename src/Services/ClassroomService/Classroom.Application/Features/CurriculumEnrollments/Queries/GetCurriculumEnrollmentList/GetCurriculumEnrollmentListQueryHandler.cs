using Classroom.Application.Common.Interfaces;
using Classroom.Application.Common.Interfaces.Cache;
using Classroom.Application.Extensions.Mapping;
using Classroom.Application.Models.EnrollmentModels;
using Infrastructure.Abstractions.Paging;
using Infrastructure.Common.Paging;
using MediatR;
using Shared.Enums;

namespace Classroom.Application.Features.CurriculumEnrollments.Queries.GetCurriculumEnrollmentList
{
    public class GetCurriculumEnrollmentListQueryHandler
        : IRequestHandler<GetCurriculumEnrollmentListQuery, PageList<CurriculumEnrollmentModel>>
    {
        private readonly IClassroomUnitOfWork _unitOfWork;
        private readonly ICourseCacheService _courseCache;

        public GetCurriculumEnrollmentListQueryHandler(
            IClassroomUnitOfWork unitOfWork,
            ICourseCacheService courseCacheService
        )
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _courseCache =
                courseCacheService ?? throw new ArgumentNullException(nameof(courseCacheService));
        }

        public async Task<PageList<CurriculumEnrollmentModel>> Handle(
            GetCurriculumEnrollmentListQuery request,
            CancellationToken cancellationToken
        )
        {
            var param = request.CurriculumEnrollmentParams;

            var enrollments = await _unitOfWork.CourseEnrollments.GetByPageFilter(
                pageRequest: new PageRequest
                {
                    PageNumber = param.PageNumber,
                    PageSize = param.PageSize,
                },
                sortExpression: e => e.EnrolledAt,
                predicate: e =>
                    (!param.StudentId.HasValue || e.StudentId == param.StudentId)
                    && (!param.CurriculumId.HasValue || e.CourseId == param.CurriculumId)
                    && (
                        param.Status.HasValue
                            ? e.Status == param.Status.Value
                            : e.Status != EnrollmentStatus.Dropped
                    ),
                cancellationToken: cancellationToken
            );

            // Get distinct CourseIds from the enrollments
            var courseIds = enrollments.Items.Select(r => r.CourseId).Distinct().ToList();

            var courseTasks = courseIds.ToDictionary(
                id => id,
                id => _courseCache.GetByIdAsync(id, cancellationToken)
            );

            await Task.WhenAll(courseTasks.Values);

            var courses = courseTasks
                .Where(x => x.Value.Result != null)
                .ToDictionary(x => x.Key, x => x.Value.Result);

            var pagedEnrollmentModels = enrollments.MapTo(enrollment =>
            {
                var course = courses.GetValueOrDefault(enrollment.CourseId);
                return enrollment.ToEnrollmentModel(course);
            });

            return (PageList<CurriculumEnrollmentModel>)pagedEnrollmentModels;
        }
    }
}
