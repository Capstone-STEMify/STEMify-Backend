using System.ComponentModel;

namespace Identity.Domain.Enums;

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

    [Description("Organization Admin")]
    OrganizationAdmin = 5,
}
