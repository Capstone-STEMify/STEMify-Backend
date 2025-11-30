using Classroom.Application.Common.Interfaces;
using Classroom.Application.Common.Interfaces.Cache;
using Classroom.Application.Common.Interfaces.Grpc;
using Classroom.Application.Extensions.Mapping;
using Classroom.Application.Models.ClassroomModels;
using Classroom.Domain.Entities;
using MediatR;

namespace Classroom.Application.Features.Classrooms.Commands.CreateClassroom
{
    public class CreateClassroomCommandHandler
        : IRequestHandler<CreateClassroomCommand, ClassroomModel>
    {
        private readonly IClassroomUnitOfWork _unitOfWork;
        private readonly IUserCacheService _userCache;
        private readonly ICourseCacheService _courseCache;
        private readonly IGrpcOrganizationSubscriptionOrderClient _grpcOrderClient;
        public CreateClassroomCommandHandler(
            IClassroomUnitOfWork unitOfWork,
            IUserCacheService userCache,
            ICourseCacheService courseCache,
            IGrpcOrganizationSubscriptionOrderClient grpcOrderClient
        )
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _userCache = userCache ?? throw new ArgumentNullException(nameof(userCache));
            _courseCache = courseCache ?? throw new ArgumentNullException(nameof(courseCache));
            _grpcOrderClient = grpcOrderClient ?? throw new ArgumentNullException(nameof(grpcOrderClient));
        }

        public async Task<ClassroomModel> Handle(
            CreateClassroomCommand request,
            CancellationToken cancellationToken
        )
        {
            // Validate and fetch external resources if needed
            // get teacher from cache, if not found in cache, it will call gRPC to identity service
            var teacher = await _userCache.GetByIdAsync(request.TeacherId, cancellationToken);
            var course = await _courseCache.GetByIdAsync(request.CourseId, cancellationToken);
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
            // validate teacher has license in the subscription
            if (!subscription.LicenseAssignmentUserIds.Contains(request.TeacherId.ToString()))
            {
                throw new ArgumentException("The teacher does not have a license assigned in the organization subscription.");
            }

            // Convert the CreateClassroomModel to a Classroom entity
            var classroomEntity = request.ToClassroomEntity();
            classroomEntity.OrganizationId = subscription.OrganizationId;

            if (request.StudentIds != null && request.StudentIds.Count > 0)
            {
                foreach (var id in request.StudentIds)
                {
                    // validate student has license in the subscription
                    if (!subscription.LicenseAssignmentUserIds.Contains(id))
                    {
                        throw new ArgumentException($"The student with id {id} does not have a license assigned in the organization subscription.");
                    }
                }
                classroomEntity.ClassroomStudents = request.StudentIds.Select(sid => new ClassroomStudent
                {
                    StudentId = sid,
                    JoinedAt = DateTime.UtcNow
                }).ToList();
            }

            // Add classroom entity
            await _unitOfWork.Classrooms.AddAsync(classroomEntity, cancellationToken);

            // save all changes
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            // Map the Classroom entity to ClassroomModel
            var classroomModel = classroomEntity.ToClassroomModel();
            classroomModel.Teacher = teacher;
            classroomModel.Course = course;

            return classroomModel;
        }
    }
}
