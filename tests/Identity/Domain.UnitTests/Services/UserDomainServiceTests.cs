using FluentAssertions;
using Identity.Domain.Enums;
using Identity.Domain.Services;
using Identity.Domain.ValueObjects;

namespace Domain.UnitTests.Services;

[TestFixture]
public class UserDomainServiceTests
{
    private UserDomainService _userDomainService;
    private static readonly Email TestEmail = Email.Create("test@example.com");
    private static readonly UserName TestUserName = UserName.Create("testuser");

    [SetUp]
    public void SetUp()
    {
        _userDomainService = new UserDomainService();
    }

    [Test]
    public void CanChangeRole_FromStudentToTeacher_ByAdmin_ShouldReturnTrue()
    {
        // Arrange
        var currentRole = UserRole.Student;
        var newRole = UserRole.Teacher;
        var requestedByRole = UserRole.Admin;

        // Act
        var result = _userDomainService.CanChangeRole(currentRole, newRole, requestedByRole);

        // Assert
        result.Should().BeTrue();
    }

    [Test]
    public void CanChangeRole_FromTeacherToAdmin_ByStaff_ShouldReturnFalse()
    {
        // Arrange
        var currentRole = UserRole.Teacher;
        var newRole = UserRole.Admin;
        var requestedByRole = UserRole.Staff;

        // Act
        var result = _userDomainService.CanChangeRole(currentRole, newRole, requestedByRole);

        // Assert
        result.Should().BeFalse();
    }

    [Test]
    public void CanChangeRole_FromStudentToAdmin_ByTeacher_ShouldReturnFalse()
    {
        // Arrange
        var currentRole = UserRole.Student;
        var newRole = UserRole.Admin;
        var requestedByRole = UserRole.Teacher;

        // Act
        var result = _userDomainService.CanChangeRole(currentRole, newRole, requestedByRole);

        // Assert
        result.Should().BeFalse();
    }

    [TestCase(UserRole.Admin, "AdminPanel", true)]
    [TestCase(UserRole.Staff, "UserManagement", true)]
    [TestCase(UserRole.Teacher, "TeacherResources", false)]
    [TestCase(UserRole.Student, "StudentDashboard", false)]
    [TestCase(UserRole.Guest, "PublicContent", false)]
    [TestCase(UserRole.Student, "AdminPanel", false)]
    [TestCase(UserRole.Teacher, "AdminPanel", false)]
    [TestCase(UserRole.Guest, "UserManagement", false)]
    [TestCase(UserRole.Admin, "AnyResource", true)]
    [TestCase(UserRole.Teacher, "ClassroomManagement", true)]
    [TestCase(UserRole.Student, "StudentProfile", true)]
    [TestCase(UserRole.Guest, "PublicCourses", true)]
    [TestCase(UserRole.Staff, "UserManagement", true)]
    public void CanAccessResource_ShouldReturnExpectedResult(
        UserRole userRole,
        string resourceName,
        bool expected
    )
    {
        // Arrange
        var service = new UserDomainService();

        // Act
        var result = service.CanAccessResource(userRole, resourceName);

        // Assert
        result.Should().Be(expected);
    }

    [TestCase(UserRole.Teacher, true)]
    [TestCase(UserRole.Student, true)]
    [TestCase(UserRole.Admin, false)]
    [TestCase(UserRole.Staff, false)]
    [TestCase(UserRole.Guest, false)]
    public void IsProfileRequired_ShouldReturnExpectedResult(UserRole role, bool expected)
    {
        // Act
        var result = _userDomainService.IsProfileRequired(role);

        // Assert
        result.Should().Be(expected);
    }

    [TestCase(UserStatus.Pending, UserRole.Teacher, true)]
    [TestCase(UserStatus.Pending, UserRole.Student, true)]
    [TestCase(UserStatus.Pending, UserRole.Admin, true)]
    [TestCase(UserStatus.Active, UserRole.Teacher, false)]
    [TestCase(UserStatus.Disabled, UserRole.Teacher, true)]
    [TestCase(UserStatus.Deleted, UserRole.Teacher, false)]
    [TestCase(UserStatus.Locked, UserRole.Teacher, true)]
    [TestCase(UserStatus.Disabled, UserRole.Guest, false)]
    public void CanActivateUser_ShouldReturnExpectedResult(
        UserStatus currentStatus,
        UserRole role,
        bool expected
    )
    {
        // Arrange
        var service = new UserDomainService();

        // Act
        var result = service.CanActivateUser(currentStatus, role);

        // Assert
        result.Should().Be(expected);
    }
}
