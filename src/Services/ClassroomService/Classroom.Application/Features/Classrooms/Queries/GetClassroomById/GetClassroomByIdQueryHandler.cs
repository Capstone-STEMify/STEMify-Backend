using Classroom.Application.Common.Interfaces;
using Classroom.Application.Common.Interfaces.Cache;
using Classroom.Application.Extensions.Mapping;
using Classroom.Application.Models.ClassroomModels;
using Classroom.Application.Specifications.Classrooms;
using MediatR;
using Shared.Exceptions;

namespace Classroom.Application.Features.Classrooms.Queries.GetClassroomById
{
    public class GetClassroomByIdQueryHandler
        : IRequestHandler<GetClassroomByIdQuery, ClassroomModel>
    {
        private readonly IClassroomUnitOfWork _unitOfWork;
        private readonly IUserCacheService _userCache;

        public GetClassroomByIdQueryHandler(
            IClassroomUnitOfWork unitOfWork,
            IUserCacheService userCache
        )
        {
            _userCache = userCache ?? throw new ArgumentNullException(nameof(userCache));
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }

        public async Task<ClassroomModel> Handle(
            GetClassroomByIdQuery request,
            CancellationToken cancellationToken
        )
        {
            var classroom = await _unitOfWork.Classrooms.FirstOrDefaultAsync(
                new ClassroomByIdSpecification(request.Id),
                cancellationToken
            );

            if (classroom == null)
            {
                throw new NotFoundException($"Classroom with ID {request.Id} not found.");
            }

            // Get distinct studentIds from the enrollments
            var studentIds = classroom.Enrollments.Select(r => r.StudentId).Distinct().ToList();

            // Get students from cache, if not found in cache, it will call gRPC to identity service
            var studentTasks = studentIds.ToDictionary(
                id => id,
                id => _userCache.GetByIdAsync(id, cancellationToken)
            );

            await Task.WhenAll(studentTasks.Values);

            var students = studentTasks
                .Where(x => x.Value.Result != null)
                .Select(x => x.Value.Result)
                .ToList();

            // get teacher from cache, if not found in cache, it will call gRPC to identity service
            var teacher = await _userCache.GetByIdAsync(classroom.TeacherId, cancellationToken);

            var classroomResponseModel = classroom.ToClassroomModel();
            classroomResponseModel.Students = students;
            classroomResponseModel.Teacher = teacher;

            return classroomResponseModel;
        }
    }
}
