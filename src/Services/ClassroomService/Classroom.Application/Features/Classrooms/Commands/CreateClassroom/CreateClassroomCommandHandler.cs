using Classroom.Application.Common.Interfaces;
using Classroom.Application.Common.Interfaces.Grpc;
using Classroom.Application.Extensions.Mapping;
using Classroom.Domain.Entities;
using MediatR;
using Shared.Protos.Classroom;

namespace Classroom.Application.Features.Classrooms.Commands.CreateClassroom
{
    public class CreateClassroomCommandHandler
        : IRequestHandler<CreateClassroomCommand, GrpcCreateClassroomResponse>
    {
        private readonly IClassroomUnitOfWork _unitOfWork;
        private readonly IGrpcCourseClient _courseClient;
        private readonly IGrpcOrganizationSubscriptionOrderClient _grpcOrderClient;
        public CreateClassroomCommandHandler(
            IClassroomUnitOfWork unitOfWork,
            IGrpcCourseClient courseClient,
            IGrpcOrganizationSubscriptionOrderClient grpcOrderClient
        )
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _courseClient = courseClient ?? throw new ArgumentNullException(nameof(courseClient));
            _grpcOrderClient = grpcOrderClient ?? throw new ArgumentNullException(nameof(grpcOrderClient));
        }

        public async Task<GrpcCreateClassroomResponse> Handle(
            CreateClassroomCommand request,
            CancellationToken cancellationToken
        )
        {
            if(request.StudentGroups.Count <= 0)
            {
                throw new ArgumentException("Student Groups could not be empty");
            }
            // Validate and fetch external resources if needed
            var course = await _courseClient.GetCourseByIdAsync(request.CourseId);
            var subscription = await _grpcOrderClient.GetOrganizationSubscriptionByIdAsync(request.OrganizationSubscriptionOrderId);

            // validate subscription status
            if (subscription.Status != "Pending" && subscription.Status != "Active")
            {
                throw new ArgumentException("Organization subscription is not active.");
            }
            // validate classroom dates within subscription period
            var classroomStartDate = request.StartDate;
            var classroomEndDate = request.EndDate;

            var subscriptionStartDate = DateOnly.FromDateTime(subscription.StartDate.ToDateTime());
            var subscriptionEndDate = DateOnly.FromDateTime(subscription.EndDate.ToDateTime());

            if (subscriptionStartDate > classroomStartDate || subscriptionEndDate < classroomEndDate)
            {
                throw new ArgumentException("Classroom start and end date must be within the subscription period.");
            }

            List<Domain.Entities.Classroom> classroomEntities = new();

            // Convert the CreateClassroomModel to a Classroom entity
            foreach (var group in request.StudentGroups)
            {
                // Validate teacher license
                if (!subscription.LicenseAssignmentUserIds.Contains(group.TeacherId.ToString()))
                    throw new ArgumentException(
                        $"Teacher {group.TeacherId} does not have license in subscription"
                    );

                // Validate student license
                foreach (var studentId in group.StudentIds)
                {
                    if (!subscription.LicenseAssignmentUserIds.Contains(studentId))
                        throw new ArgumentException($"Student {studentId} has no valid license.");
                }

                // Build Classroom per group
                var classroom = request.ToClassroomEntity();                 // map base fields
                classroom.OrganizationId = subscription.OrganizationId;
                classroom.TeacherId = group.TeacherId;
                classroom.ClassCode = $"{course.Code}-{group.GroupCode}";    // class unique code
                classroom.Name = $"{course.Code}-{group.GroupName}";

                classroom.ClassroomStudents = group.StudentIds.Select(id => new ClassroomStudent
                {
                    StudentId = id,
                    JoinedAt = DateTime.UtcNow
                }).ToList();

                classroomEntities.Add(classroom);
            }

            // Add classroom entity
            await _unitOfWork.Classrooms.AddRangeAsync(classroomEntities, cancellationToken);

            // save all changes
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var grpcResponse = new GrpcCreateClassroomResponse
            {
                Classrooms ={classroomEntities.Select(c => new GrpcCreateClassroomModel
                                {
                                    Id = c.Id,
                                    ClassCode = c.ClassCode,
                                    ClassName = c.Name,
                                })}
            };
            return grpcResponse;
        }
    }
}
