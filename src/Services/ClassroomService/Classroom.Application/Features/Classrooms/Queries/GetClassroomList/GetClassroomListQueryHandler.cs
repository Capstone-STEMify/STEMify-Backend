using Classroom.Application.Common.Interfaces;
using Classroom.Application.Common.Interfaces.Cache;
using Classroom.Application.Extensions.Mapping;
using Classroom.Application.Models.ClassroomModels;
using Classroom.Application.Queries.Classrooms;
using Classroom.Application.Specifications.Classrooms;
using Infrastructure.Abstractions.Paging;
using MediatR;

namespace Classroom.Application.Features.Classrooms.Queries.GetClassroomList
{
    public class GetClassroomListQueryHandler
        : IRequestHandler<GetClassroomListQuery, PageList<ClassroomModel>>
    {
        private readonly IClassroomUnitOfWork _unitOfWork;
        private readonly IUserCacheService _userCache;
        private readonly ICurriculumCacheService _curriculumCache;

        public GetClassroomListQueryHandler(
            IClassroomUnitOfWork unitOfWork,
            IUserCacheService userCache,
            ICurriculumCacheService curriculumCache)
        {
            _unitOfWork = unitOfWork;
            _userCache = userCache;
            _curriculumCache = curriculumCache;
        }
        public async Task<PageList<ClassroomModel>> Handle(
            GetClassroomListQuery request,
            CancellationToken cancellationToken
        )
        {
            var param = request.ClassroomParams;
            var spec = new ClassroomSpecification(param);

            var classrooms = await _unitOfWork.Classrooms.GetAllAsync(spec, cancellationToken);
            var totalCount = await _unitOfWork.Classrooms.CountAsync(spec, cancellationToken);

            var classroomList = classrooms.Select(c => c.ToClassroomModel()).ToList();
            var tasks = classroomList.Select(async classroom =>
            {
                // Lấy TeacherId và CurriculumId từ entity tương ứng
                var entity = classrooms.FirstOrDefault(e => e.Id == classroom.Id);
                if (entity != null)
                {
                    classroom.Teacher = await _userCache.GetByIdAsync(entity.TeacherId, cancellationToken);
                    classroom.Curriculum = await _curriculumCache.GetByIdAsync(entity.CurriculumId, cancellationToken);
                    classroom.NumberOfStudents = entity.ClassroomStudents.Count;
                }
            });

            await Task.WhenAll(tasks);

            var result = new PageList<ClassroomModel>(
                classroomList,
                param.PageNumber,
                param.PageSize,
                totalCount
            );
            return result;
        }
    }
}
