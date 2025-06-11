using Classroom.Application.Extensions.Mapping;
using Classroom.Application.Models.ClassroomModels;
using Classroom.Application.Specifications.Classrooms;
using Contracts.Common.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Net.Http.Headers;
using System.Reflection.Metadata;
using System.Xml.Linq;

namespace Classroom.Application.Features.Classrooms.Commands.CreateClassroom
{
    public class CreateClassroomCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<CreateClassroomCommand, ClassroomModel>
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        public async Task<ClassroomModel> Handle(CreateClassroomCommand request, CancellationToken cancellationToken)
        {
            var createClassroomModel = request.CreateClassroomModel;

            // TODO: Validate and fetch external resources if needed
            

            // Convert the CreateClassroomModel to a Classroom entity
            var classroomEntity = createClassroomModel.ToClassroomEntity();

            // Get file from Form if provided
            if (createClassroomModel.CoverImage != null)
            {
                // Try to upload the file and get the URL
                var coverImageUrl = await UploadFileAsync(createClassroomModel.CoverImage);

                if (string.IsNullOrEmpty(coverImageUrl))
                {
                    throw new InvalidOperationException("Failed to upload image");
                }
                classroomEntity.CoverImageUrl = coverImageUrl;
            }

            // generate class code
            classroomEntity.ClassCode = GenerateClassCode(classroomEntity.Name);

            // Add classroom entity
            await _unitOfWork.Repository<Domain.Entities.Classroom, int>().CreateAsync(classroomEntity);

            // Publish events to queue if any

            // save all changes
            var result = await _unitOfWork.CommitAsync();
            if (result > 0)
            {
                // Get classroom and return after successful creation
                classroomEntity = await _unitOfWork.Repository<Domain.Entities.Classroom, int>().GetEntityWithSpecAsync(new ClassroomSpecification(classroomEntity.Id));
                return classroomEntity.ToClassroomModel();
            }
            else
            {
                throw new InvalidOperationException("Failed to create classroom");
            }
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
            var initials = string.Join("", className
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select(word => char.ToUpper(word[0])));

            var timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");

            return $"{initials}-{timestamp}";
        }

    }
}
