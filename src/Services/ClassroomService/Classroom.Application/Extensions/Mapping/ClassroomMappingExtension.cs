using Classroom.Application.Models.ClassroomModels;

namespace Classroom.Application.Extensions.Mapping
{
    public static class ClassroomMappingExtension
    {
        public static ClassroomModel ToClassroomModel(this Domain.Entities.Classroom classroom)
        {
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
    }
}
