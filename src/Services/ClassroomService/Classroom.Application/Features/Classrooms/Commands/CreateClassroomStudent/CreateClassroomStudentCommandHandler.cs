using Classroom.Application.Common.Interfaces;
using Classroom.Application.Common.Interfaces.Cache;
using Classroom.Domain.Entities;
using MediatR;
using Shared.Exceptions;
using Shared.Protos.Classroom;

namespace Classroom.Application.Features.Classrooms.Commands.CreateClassroomStudent
{
    public class CreateClassroomStudentCommandHandler : IRequestHandler<CreateClassroomStudentCommand, Unit>
    {
        private readonly IClassroomUnitOfWork _unitOfWork;
        private readonly IUserCacheService _userCacheService;
        public CreateClassroomStudentCommandHandler(
            IClassroomUnitOfWork unitOfWork,
            IUserCacheService userCacheService)
        {
            _unitOfWork = unitOfWork;
            _userCacheService = userCacheService;
        }
        public async Task<Unit> Handle(CreateClassroomStudentCommand request, CancellationToken cancellationToken)
        {
            var classroom = await _unitOfWork.Classrooms.FindByIdAsync(request.ClassroomId, cancellationToken);
            if(classroom == null)
            {
                throw new NotFoundException("Classroom not found");
            }
            List<ClassroomStudent> classroomStudents = [];
            foreach (var studentId in request.StudentIds)
            {
                var user = await _userCacheService.GetByIdAsync(Guid.Parse(studentId), cancellationToken);
                var classroomStudent = new ClassroomStudent
                {
                    ClassroomId = request.ClassroomId,
                    StudentId = studentId,
                    JoinedAt = DateTime.UtcNow
                };
                classroomStudents.Add(classroomStudent);
            }
            await _unitOfWork.ClassroomStudents.AddRangeAsync(classroomStudents);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Unit.Value;
        }
    }
}
