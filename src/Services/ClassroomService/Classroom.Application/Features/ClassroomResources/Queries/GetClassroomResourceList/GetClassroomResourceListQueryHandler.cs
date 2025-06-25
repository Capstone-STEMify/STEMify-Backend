using Classroom.Application.Common.Interfaces;
using Classroom.Application.Common.Interfaces.Cache;
using Classroom.Application.Models.ClassroomModels;
using Infrastructure.Abstractions.Paging;
using MediatR;

namespace Classroom.Application.Features.ClassroomResources.Queries.GetClassroomResourceList
{
    public class GetClassroomResourceListQueryHandler
        : IRequestHandler<GetClassroomResourceListQuery, PageList<ClassroomResourceModel>>
    {
        private readonly IClassroomUnitOfWork _unitOfWork;
        private readonly ICourseCacheService _courseCache;

        public GetClassroomResourceListQueryHandler(
            IClassroomUnitOfWork unitOfWork,
            ICourseCacheService courseCacheService
        )
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _courseCache =
                courseCacheService ?? throw new ArgumentNullException(nameof(courseCacheService));
        }

        public async Task<PageList<ClassroomResourceModel>> Handle(
            GetClassroomResourceListQuery request,
            CancellationToken cancellationToken
        )
        {
            var param = request.ClassroomResourceParams;
            //var spec = new ClassroomResourceByClassroomIdSpecification(param);

            var classroomResources = await _unitOfWork.ClassroomResources.FindAsync(x =>
                x.ClassroomId == param.ClassroomId
            );

            // Get distinct CourseIds from the classroom resources
            var courseIds = classroomResources.Select(r => r.CourseId).Distinct().ToList();

            var courseTasks = courseIds.ToDictionary(
                id => id,
                id => _courseCache.GetByIdAsync(id, cancellationToken)
            );

            await Task.WhenAll(courseTasks.Values);

            var courses = courseTasks
                .Where(x => x.Value.Result != null)
                .ToDictionary(x => x.Key, x => x.Value.Result);

            // Mapping ClassroomResource → ClassroomResourceModel
            var result = classroomResources
                .Select(res =>
                {
                    return new ClassroomResourceModel
                    {
                        Id = res.Id,
                        ClassroomId = res.ClassroomId,
                        Course = courses.TryGetValue(res.CourseId, out var course) ? course : null,
                    };
                })
                .ToList();

            return new PageList<ClassroomResourceModel>(
                result,
                param.PageNumber,
                param.PageSize,
                classroomResources.Count
            );
        }
    }
}
