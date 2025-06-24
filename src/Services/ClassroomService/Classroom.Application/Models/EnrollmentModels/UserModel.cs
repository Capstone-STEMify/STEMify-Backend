using Classroom.Domain.Enums;

namespace Classroom.Application.Models.EnrollmentModels
{
    public class UserModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public UserRole Role { get; set; } 
    }
}
