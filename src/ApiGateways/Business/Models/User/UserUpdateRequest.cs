namespace Business.Models.User
{
    public class UserUpdateRequest
    {
        public string? Email { get; set; }
        public string? UserName { get; set; }
        public string? FullName { get; set; }
    }
}
