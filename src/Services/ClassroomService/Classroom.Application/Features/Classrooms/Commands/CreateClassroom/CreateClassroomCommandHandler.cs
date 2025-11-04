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
        private readonly ICurriculumCacheService _curriculumCache;
        private readonly IGrpcOrganizationSubscriptionOrderClient _grpcOrderClient;
        private readonly IGrpcUserClient _grpcUserClient;
        public CreateClassroomCommandHandler(
            IClassroomUnitOfWork unitOfWork,
            IUserCacheService userCache,
            ICurriculumCacheService curriculumCache,
            IGrpcOrganizationSubscriptionOrderClient grpcOrderClient,
            IGrpcUserClient grpcUserClient
        )
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _userCache = userCache ?? throw new ArgumentNullException(nameof(userCache));
            _curriculumCache = curriculumCache ?? throw new ArgumentNullException(nameof(curriculumCache));
            _grpcOrderClient = grpcOrderClient ?? throw new ArgumentNullException(nameof(grpcOrderClient));
            _grpcUserClient = grpcUserClient;
        }

        public async Task<ClassroomModel> Handle(
            CreateClassroomCommand request,
            CancellationToken cancellationToken
        )
        {
            // Validate and fetch external resources if needed
            // get teacher from cache, if not found in cache, it will call gRPC to identity service
            var teacher = await _userCache.GetByIdAsync(request.TeacherId, cancellationToken);
            var curriculum = await _curriculumCache.GetByIdAsync(request.CurriculumId, cancellationToken);
            var subscription = await _grpcOrderClient.GetOrganizationSubscriptionByIdAsync(request.OrganizationSubscriptionOrderId);

            // validate subscription status
            if (subscription.Status != "Pending" && subscription.Status != "Active")
            {
                throw new ArgumentException("Organization subscription is not active.");
            }
            // validate classroom dates within subscription period
            if (subscription.StartDate.ToDateTime() > request.StartDate.ToDateTime(TimeOnly.MinValue) ||
               subscription.EndDate.ToDateTime() < request.EndDate.ToDateTime(TimeOnly.MaxValue))
            {
                throw new ArgumentException("Classroom start and end date must be within the subscription period.");
            }
            // validate teacher has license in the subscription
            if (!subscription.LicenseAssignmentUserIds.Contains(request.TeacherId.ToString()))
            {
                throw new ArgumentException("The teacher does not have a license assigned in the organization subscription.");
            }
            // validate curriculum is included in the subscription
            if (!subscription.Curriculums.Any(c => c.Id == request.CurriculumId))
            {
                throw new ArgumentException("The curriculum is not included in the organization subscription.");
            }

            // Convert the CreateClassroomModel to a Classroom entity
            var classroomEntity = request.ToClassroomEntity();
            classroomEntity.OrganizationId = subscription.OrganizationId;

            if(request.StudentEmails != null && request.StudentEmails.Count > 0)
            {
                var studentIds = await _grpcUserClient.GetUsersByEmailsAsync(request.StudentEmails);
                foreach (var student in studentIds)
                {
                    // validate student has license in the subscription
                    if (!subscription.LicenseAssignmentUserIds.Contains(student.UserId.ToString()))
                    {
                        throw new ArgumentException($"The student with email {student.Email} does not have a license assigned in the organization subscription.");
                    }
                }
                classroomEntity.ClassroomStudents = studentIds.Select(s => new ClassroomStudent
                {
                    StudentId = s.UserId,
                    JoinedAt = DateTime.UtcNow
                }).ToList(); 
            }

            // generate class code
            classroomEntity.ClassCode = GenerateClassCode(classroomEntity.Name);

            // Add classroom entity
            await _unitOfWork.Classrooms.AddAsync(classroomEntity, cancellationToken);

            // save all changes
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            // Map the Classroom entity to ClassroomModel
            var classroomModel = classroomEntity.ToClassroomModel();
            classroomModel.Teacher = teacher;
            classroomModel.Curriculum = curriculum;

            return classroomModel;
        }

        /// <summary>
        /// Generates a unique class code based on the initials of the class name
        /// and the current UTC timestamp (to the second).
        /// </summary>
        private string GenerateClassCode(string className)
        {
            var random = Guid.NewGuid().ToString("N")[..4].ToUpper();
            var code = $"C{DateTime.UtcNow:ddMMyy}-{random}";

            return code;
        }
    }
}
