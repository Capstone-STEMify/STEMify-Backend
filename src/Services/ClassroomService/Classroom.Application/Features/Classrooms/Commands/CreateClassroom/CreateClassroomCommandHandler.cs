using Classroom.Application.Common.Interfaces;
using Classroom.Application.Common.Interfaces.Cache;
using Classroom.Application.Extensions.Mapping;
using Classroom.Application.Models.ClassroomModels;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Classroom.Application.Features.Classrooms.Commands.CreateClassroom
{
    public class CreateClassroomCommandHandler
        : IRequestHandler<CreateClassroomCommand, ClassroomModel>
    {
        private readonly IClassroomUnitOfWork _unitOfWork;
        private readonly IUserCacheService _userCache;

        public CreateClassroomCommandHandler(
            IClassroomUnitOfWork unitOfWork,
            IUserCacheService userCache
        )
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _userCache = userCache ?? throw new ArgumentNullException(nameof(userCache));
        }

        public async Task<ClassroomModel> Handle(
            CreateClassroomCommand request,
            CancellationToken cancellationToken
        )
        {
            // Validate and fetch external resources if needed
            // get teacher from cache, if not found in cache, it will call gRPC to identity service
            var teacher = await _userCache.GetByIdAsync(request.TeacherId, cancellationToken);

            // Convert the CreateClassroomModel to a Classroom entity
            var classroomEntity = request.ToClassroomEntity();

            // Get file from Form if provided
            //if (createClassroomModel.CoverImage != null)
            //{
            //    // Try to upload the file and get the URL
            //    var coverImageUrl = await UploadFileAsync(createClassroomModel.CoverImage);

            //    if (string.IsNullOrEmpty(coverImageUrl))
            //    {
            //        throw new InvalidOperationException("Failed to upload image");
            //    }
            //    classroomEntity.CoverImageUrl = coverImageUrl;
            //}

            // generate class code
            classroomEntity.ClassCode = GenerateClassCode(classroomEntity.Name);

            // Add classroom entity
            await _unitOfWork.Classrooms.AddAsync(classroomEntity, cancellationToken);

            // Publish events to queue if any

            // save all changes
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            // Map the Classroom entity to ClassroomModel
            var classroomModel = classroomEntity.ToClassroomModel();
            classroomModel.Teacher = teacher;

            return classroomModel;
        }

        /// <summary>
        /// Uploads a file and returns the URL or path of the uploaded file.
        /// </summary>
        /// <param name="file">The file to upload.</param>
        /// <returns>
        /// The URL or file path of the uploaded file, or null if upload fails.
        /// </returns>
        private async Task<string?> UploadFileAsync(IFormFile file)
        {
            // TODO: Implement file upload logic here.

            return null;
        }

        /// <summary>
        /// Generates a unique class code based on the initials of the class name
        /// and the current UTC timestamp (to the second).
        /// </summary>
        private string GenerateClassCode(string className)
        {
            var initials = string.Join(
                "",
                className
                    .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                    .Select(word => char.ToUpper(word[0]))
            );

            var timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");

            return $"{initials}-{timestamp}";
        }
    }
}
