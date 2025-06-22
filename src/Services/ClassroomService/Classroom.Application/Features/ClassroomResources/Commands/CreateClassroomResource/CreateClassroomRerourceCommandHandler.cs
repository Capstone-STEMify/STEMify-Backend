using Classroom.Application.Common.Interfaces;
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
        private readonly IGrpcCourseClient _grpcCourseClient;

        public CreateClassroomRerourceCommandHandler(IClassroomUnitOfWork unitOfWork, IGrpcCourseClient courseClient)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _grpcCourseClient = courseClient ?? throw new ArgumentNullException(nameof(courseClient));
        }
        public async Task<ClassroomResourceModel> Handle(CreateClassroomResourceCommand request, CancellationToken cancellationToken)
        {
            // Validate and fetch external data
            var course = await _unitOfWork.Courses.FindByIdAsync(request.CourseId, cancellationToken);
            if(course == null)
            {
                course = await _grpcCourseClient.GetCourseByIdAsync(request.CourseId);
                if (course == null)
                {
                    throw new InvalidOperationException($"Course with ID {request.CourseId} not found.");
                }
                await _unitOfWork.Courses.AddAsync(course, cancellationToken);
            }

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
            var createdClassroomResource = await _unitOfWork.ClassroomResources
                .FirstOrDefaultAsync(new ClassroomResourceWithIncludesSpecification(), cancellationToken);
            if (createdClassroomResource == null)
            {
                throw new InvalidOperationException("Failed to retrieve the created classroom resource.");
            }
            return createdClassroomResource.ToClassroomResourceModel();
        }
    }
}
