using Classroom.Application.Models.ClassroomModels;

namespace Classroom.Application.Extensions.Mapping
{
    public static class ClassroomMappingExtension
    {
        public static ClassroomModel ToClassroomModel(this Domain.Entities.Classroom classroom)
        {
            if (classroom == null)
            {
                throw new ArgumentNullException(nameof(classroom), "Classroom cannot be null");
            }
            return new ClassroomModel
            {
                Id = classroom.Id,
                Name = classroom.Name,
                Description = classroom.Description,
                CreatedAt = classroom.CreatedAt,
                UpdatedAt = classroom.UpdatedAt,
                ClassCode = classroom.ClassCode,
                TeacherId = classroom.TeacherId,
                CoverImageUrl = classroom.CoverImageUrl,
                EndDate = classroom.EndDate,
                Grade = classroom.Grade,
                NumberOfStudents = classroom.Enrollments?.Count ?? 0,
                StartDate = classroom.StartDate,
                ResourceIds = classroom.Resources?.Select(r => r.Id).ToList() ?? [],
                Status = classroom.Status.ToString(),
            };
        }

        public static Domain.Entities.Classroom ToClassroomEntity(this CreateClassroomModel createClassroomModel)
        {
            if (createClassroomModel == null)
            {
                throw new ArgumentNullException(nameof(createClassroomModel), "CreateClassroomModel cannot be null");
            }
            return new Domain.Entities.Classroom
            {
                Name = createClassroomModel.Name,
                Description = createClassroomModel.Description,
                TeacherId = createClassroomModel.TeacherId,
                EndDate = createClassroomModel.EndDate,
                Grade = createClassroomModel.Grade,
                StartDate = createClassroomModel.StartDate,
                Status = Domain.Enums.ClassroomStatus.Active, // Default status
            };
        }
    }
}
