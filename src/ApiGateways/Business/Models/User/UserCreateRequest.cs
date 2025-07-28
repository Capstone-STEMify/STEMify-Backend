using Shared.Enums;

namespace Business.Models.User
{
    public class UserCreateRequest
    {
        public string Email { get; init; } = string.Empty;
        public string UserName { get; init; } = string.Empty;
        public string Password { get; init; } = string.Empty;
        public UserRole Role { get; init; } = UserRole.Student;
        public string? FirstName { get; init; }
        public string? LastName { get; init; }
    }
}
