using Classroom.Application.Common.Interfaces;
using Classroom.Application.Common.Interfaces.Cache;
using Classroom.Application.Extensions.Mapping;
using Classroom.Application.Models.ClassroomModels;
using Classroom.Application.Models.EnrollmentModels;
using Classroom.Application.Specifications.Classrooms;
using Classroom.Domain.Entities;
using MediatR;
using Shared.Exceptions;

namespace Classroom.Application.Features.Classrooms.Queries.GetClassroomById
{
    public class GetClassroomByIdQueryHandler
        : IRequestHandler<GetClassroomByIdQuery, ClassroomModel>
    {
        private readonly IClassroomUnitOfWork _unitOfWork;
        private readonly IUserCacheService _userCache;
        private readonly ICurriculumCacheService _curriculumCache;
        public GetClassroomByIdQueryHandler(
            IClassroomUnitOfWork unitOfWork,
            IUserCacheService userCache,
            ICurriculumCacheService curriculumCache
        )
        {
            _userCache = userCache ?? throw new ArgumentNullException(nameof(userCache));
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _curriculumCache = curriculumCache;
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

            // get teacher from cache, if not found in cache, it will call gRPC to identity service
            var teacher = await _userCache.GetByIdAsync(classroom.TeacherId, cancellationToken);
            var curriculum = await _curriculumCache.GetByIdAsync(classroom.CurriculumId, cancellationToken);
            List<UserModel> students = [];
            var tasks = classroom.ClassroomStudents.Select(async cs =>
            {
                var student = await _userCache.GetByIdAsync(Guid.Parse(cs.StudentId), cancellationToken);
                students.Add(student);
            });
            await Task.WhenAll(tasks);

            var classroomResponseModel = classroom.ToClassroomModel();
            classroomResponseModel.Teacher = teacher;
            classroomResponseModel.Curriculum = curriculum;
            classroomResponseModel.NumberOfStudents = classroom.ClassroomStudents.Count;
            classroomResponseModel.Students = students;

            return classroomResponseModel;
        }
    }
}
