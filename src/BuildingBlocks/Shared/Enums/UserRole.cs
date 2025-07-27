using System.ComponentModel;

namespace Shared.Enums
{
    public enum UserRole
    {
        [Description("Guest")]
        Guest = 0,

        [Description("Student")]
        Student = 1,

        [Description("Teacher")]
        Teacher = 2,

        [Description("Staff")]
        Staff = 3,

        [Description("Admin")]
        Admin = 4,
    }
}
