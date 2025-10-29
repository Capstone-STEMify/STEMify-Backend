using Classroom.Application.Common.Interfaces;
using Classroom.Application.Common.Interfaces.Cache;
using Classroom.Application.Common.Interfaces.Grpc;
using Classroom.Domain.Entities;
using MediatR;
using Shared.Exceptions;
using Shared.Protos.Classroom;

namespace Classroom.Application.Features.Classrooms.Commands.CreateClassroomStudent
{
    public class CreateClassroomStudentCommandHandler : IRequestHandler<CreateClassroomStudentCommand, Unit>
    {
        private readonly IClassroomUnitOfWork _unitOfWork;
        IGrpcOrganizationSubscriptionOrderClient _grpcOrderClient;
        public CreateClassroomStudentCommandHandler(
            IClassroomUnitOfWork unitOfWork,
            IGrpcOrganizationSubscriptionOrderClient grpcOrderClient)
        {
            _unitOfWork = unitOfWork;
            _grpcOrderClient = grpcOrderClient;
        }
        public async Task<Unit> Handle(CreateClassroomStudentCommand request, CancellationToken cancellationToken)
        {
            var classroom = await _unitOfWork.Classrooms.FindByIdAsync(request.ClassroomId, cancellationToken);
            if(classroom == null)
            {
                throw new NotFoundException("Classroom not found");
            }

            // get organization subscription
            var subscription = await _grpcOrderClient.GetOrganizationSubscriptionByIdAsync(classroom.OrganizationSubscriptionOrderId);

            List<ClassroomStudent> classroomStudents = [];
            foreach (var studentId in request.StudentIds)
            {
                // validate student has license in the subscription
                if (!subscription.LicenseAssignmentUserIds.Contains(studentId))
                {
                    throw new ArgumentException($"The student with ID {studentId} does not have a license assigned in the organization subscription.");
                }
                var existedclassroomStudent = await _unitOfWork.ClassroomStudents.FindAsync(c => c.StudentId == studentId && c.ClassroomId == request.ClassroomId, cancellationToken);
                if (existedclassroomStudent != null && existedclassroomStudent.Count > 0)
                    throw new ArgumentException($"The student with ID {studentId} already exist in this classroom.");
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
