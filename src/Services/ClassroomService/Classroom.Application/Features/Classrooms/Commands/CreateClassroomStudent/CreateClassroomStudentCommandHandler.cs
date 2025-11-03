using Classroom.Application.Common.Interfaces;
using Classroom.Application.Common.Interfaces.Grpc;
using Classroom.Domain.Entities;
using MediatR;
using Shared.Exceptions;

namespace Classroom.Application.Features.Classrooms.Commands.CreateClassroomStudent
{
    public class CreateClassroomStudentCommandHandler : IRequestHandler<CreateClassroomStudentCommand, Unit>
    {
        private readonly IClassroomUnitOfWork _unitOfWork;
        IGrpcOrganizationSubscriptionOrderClient _grpcOrderClient;
        IGrpcUserClient _grpcUserClient;
        public CreateClassroomStudentCommandHandler(
            IClassroomUnitOfWork unitOfWork,
            IGrpcOrganizationSubscriptionOrderClient grpcOrderClient,
            IGrpcUserClient grpcUserClient)
        {
            _unitOfWork = unitOfWork;
            _grpcOrderClient = grpcOrderClient;
            _grpcUserClient = grpcUserClient;
        }
        public async Task<Unit> Handle(CreateClassroomStudentCommand request, CancellationToken cancellationToken)
        {
            var classroom = await _unitOfWork.Classrooms.FindByIdAsync(request.ClassroomId, cancellationToken);
            if (classroom == null)
            {
                throw new NotFoundException("Classroom not found");
            }

            // get organization subscription
            var subscription = await _grpcOrderClient.GetOrganizationSubscriptionByIdAsync(classroom.OrganizationSubscriptionOrderId);

            List<ClassroomStudent> classroomStudents = [];
            List<string> userIds = (request.StudentEmails != null && request.StudentEmails.Count > 0)
                ? await GetUserIdsByEmails(request.StudentEmails)
                : request.StudentIds ?? new();

            foreach (var studentId in userIds)
            {
                // validate student has license in the subscription
                if (!subscription.LicenseAssignmentUserIds.Contains(studentId))
                {
                    throw new ArgumentException($"The student with ID {studentId} does not have a license assigned in the organization subscription.");
                }
                var existed = await _unitOfWork.ClassroomStudents.AnyAsync(c => c.StudentId == studentId && c.ClassroomId == request.ClassroomId, cancellationToken);
                if (existed)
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

        private async Task<List<string>> GetUserIdsByEmails(List<string> studentEmails)
        {
            var users = await _grpcUserClient.GetUsersByEmailsAsync(studentEmails);
            var userIds = users.Select(u => u.UserId).ToList();

            return userIds;
        }
    }
}
