using Identity.Domain.Entities;
using Identity.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace Identity.Infrastructure.Identity
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        // Additional properties for domain logic
        public UserRole Role { get; set; }
        public UserStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime? LastLoginAt { get; set; }
        public DateTime? EmailConfirmedAt { get; set; }

        // Navigation properties for TPT
        public TeacherProfile? TeacherProfile { get; set; }
        public StudentProfile? StudentProfile { get; set; }
    }
}
