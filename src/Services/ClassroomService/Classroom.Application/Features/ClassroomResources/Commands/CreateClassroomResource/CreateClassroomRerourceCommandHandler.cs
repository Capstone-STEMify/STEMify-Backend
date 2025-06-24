using Classroom.Application.Common.Interfaces;
using Classroom.Application.Common.Interfaces.Cache;
using Classroom.Application.Common.Interfaces.Grpc;
using Classroom.Application.Extensions.Mapping;
using Classroom.Application.Features.Resources.Commands.CreateResource;
using Classroom.Application.Models.ClassroomModels;
using Classroom.Application.Specifications.ClassroomResources;
using Classroom.Domain.Entities;
using MediatR;

namespace Classroom.Application.Features.ClassroomResources.Commands.CreateClassroomResource
{
    public class CreateClassroomRerourceCommandHandler : IRequestHandler<CreateClassroomResourceCommand, ClassroomResourceModel>
    {
        private readonly IClassroomUnitOfWork _unitOfWork;
        private readonly ICourseCacheService _courseCacheService;

        public CreateClassroomRerourceCommandHandler(IClassroomUnitOfWork unitOfWork, ICourseCacheService courseCacheService)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _courseCacheService = courseCacheService ?? throw new ArgumentNullException(nameof(courseCacheService));
        }
        public async Task<ClassroomResourceModel> Handle(CreateClassroomResourceCommand request, CancellationToken cancellationToken)
        {
            // Check if the classroom resource already exists
            var exists = await _unitOfWork.ClassroomResources.AnyAsync(
                                x => x.ClassroomId == request.ClassroomId && x.CourseId == request.CourseId,
                                cancellationToken);

            if (exists)
            {
                throw new InvalidOperationException($"Course {request.CourseId} has already been assigned to classroom {request.ClassroomId}.");
            }
            // Validate and fetch external data
            var course = await _courseCacheService.GetByIdAsync(request.CourseId, cancellationToken);

            // Convert command to entity
            var classroomResource = new ClassroomResource
            {
                ClassroomId = request.ClassroomId,
                CourseId = course.Id,
            };

            // Add classroom resource
            await _unitOfWork.ClassroomResources.AddAsync(classroomResource, cancellationToken);

            // Save all changes
            var result = (await _unitOfWork.SaveChangesAsync(cancellationToken)) > 0;

            if(!result)
            {
                throw new InvalidOperationException("Failed to add classroom resource.");
            }

            // Return the created resource as a model after successful creation
            var createdClassroomResource = new ClassroomResourceModel
            {
                Id = classroomResource.Id,
                ClassroomId = classroomResource.ClassroomId,
                Course = course
            };
            return createdClassroomResource;
        }
    }
}
