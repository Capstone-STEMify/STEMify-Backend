using Classroom.Application.Common.Interfaces;
using Classroom.Application.Extensions.Mapping;
using Classroom.Application.Models.ClassroomModels;
using Classroom.Application.Specifications.Classrooms;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Classroom.Application.Features.Classrooms.Commands.CreateClassroom
{
    public class CreateClassroomCommandHandler(IClassroomUnitOfWork unitOfWork)
        : IRequestHandler<CreateClassroomCommand, ClassroomModel>
    {
        private readonly IClassroomUnitOfWork _unitOfWork = unitOfWork;

        public async Task<ClassroomModel> Handle(
            CreateClassroomCommand request,
            CancellationToken cancellationToken
        )
        {
            // TODO: Validate and fetch external resources if needed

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
            // Get classroom and return after successful creation
            classroomEntity = await _unitOfWork.Classrooms.FirstOrDefaultAsync(
                new ClassroomByIdSpecification(classroomEntity.Id)
            );
            return classroomEntity.ToClassroomModel();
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
