using FluentAssertions;
using Identity.Domain.Enums;
using Identity.Domain.Services;
using Identity.Domain.ValueObjects;

namespace Domain.UnitTests.Services;

[TestFixture]
public class UserBusinessRulesTests
{
    private UserDomainService _userDomainService;
    private static readonly Email TestEmail = Email.Create("test@example.com");
    private static readonly UserName TestUserName = UserName.Create("testuser");
    private static readonly FullName TestFullName = FullName.Create("Test User");

    [SetUp]
    public void SetUp()
    {
        _userDomainService = new UserDomainService();
    }

    #region Complex Role Change Rules

    [Test]
    public void CanChangeRole_FromStudentToTeacher_WithRequiredConditions_ShouldReturnTrue()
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
    public void CanChangeRole_FromTeacherToAdmin_ByNonSuperUser_ShouldReturnFalse()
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
    public void CanChangeRole_ToSameRole_ShouldReturnFalse()
    {
        // Arrange
        var currentRole = UserRole.Teacher;
        var newRole = UserRole.Teacher;
        var requestedByRole = UserRole.Admin;

        // Act
        var result = _userDomainService.CanChangeRole(currentRole, newRole, requestedByRole);

        // Assert
        result.Should().BeFalse("Cannot change to the same role");
    }

    [TestCase(UserRole.Guest, UserRole.Student, UserRole.Staff, false)]
    [TestCase(UserRole.Guest, UserRole.Teacher, UserRole.Admin, false)]
    [TestCase(UserRole.Student, UserRole.Admin, UserRole.Teacher, false)]
    [TestCase(UserRole.Teacher, UserRole.Admin, UserRole.Staff, false)]
    [TestCase(UserRole.Admin, UserRole.Staff, UserRole.Admin, true)]
    [TestCase(UserRole.Staff, UserRole.Teacher, UserRole.Admin, true)]
    public void CanChangeRole_WithVariousScenarios_ShouldReturnExpectedResult(
        UserRole currentRole,
        UserRole newRole,
        UserRole requestedByRole,
        bool expected
    )
    {
        // Act
        var result = _userDomainService.CanChangeRole(currentRole, newRole, requestedByRole);

        // Assert
        result.Should().Be(expected);
    }

    #endregion

    #region Complex Resource Access Rules

    [TestCase(UserRole.Admin, "AdminPanel", true)]
    [TestCase(UserRole.Admin, "UserManagement", true)]
    [TestCase(UserRole.Admin, "SystemSettings", true)]
    [TestCase(UserRole.Staff, "UserManagement", true)]
    [TestCase(UserRole.Staff, "AdminPanel", false)]
    [TestCase(UserRole.Teacher, "ClassroomManagement", true)]
    [TestCase(UserRole.Teacher, "CourseCreation", true)]
    [TestCase(UserRole.Teacher, "UserManagement", false)]
    [TestCase(UserRole.Student, "StudentDashboard", true)]
    [TestCase(UserRole.Student, "CourseEnrollment", true)]
    [TestCase(UserRole.Student, "ClassroomManagement", false)]
    [TestCase(UserRole.Guest, "PublicContent", true)]
    [TestCase(UserRole.Guest, "PublicCourses", true)]
    [TestCase(UserRole.Guest, "StudentDashboard", false)]
    public void CanAccessResource_WithComplexRules_ShouldReturnExpectedResult(
        UserRole userRole,
        string resourceName,
        bool expected
    )
    {
        // Act
        var result = _userDomainService.CanAccessResource(userRole, resourceName);

        // Assert
        result.Should().Be(expected);
    }

    [Test]
    public void CanAccessResource_WithResourceContainingSpecialCharacters_ShouldHandleCorrectly()
    {
        // Arrange
        var resourceNames = new[]
        {
            "Course-Management",
            "User_Profile",
            "System.Settings",
            "Admin@Panel",
            "Resources/Files",
        };

        // Act & Assert
        foreach (var resourceName in resourceNames)
        {
            var adminResult = _userDomainService.CanAccessResource(UserRole.Admin, resourceName);
            adminResult.Should().BeTrue($"Admin should access {resourceName}");

            var guestResult = _userDomainService.CanAccessResource(UserRole.Guest, resourceName);
            // Guests can only access public resources
            var expectedGuestResult = resourceName.StartsWith(
                "Public",
                StringComparison.OrdinalIgnoreCase
            );
            guestResult.Should().Be(expectedGuestResult);
        }
    }

    #endregion

    #region Profile Requirements Rules

    [TestCase(UserRole.Teacher, true)]
    [TestCase(UserRole.Student, true)]
    [TestCase(UserRole.Admin, false)]
    [TestCase(UserRole.Staff, false)]
    [TestCase(UserRole.Guest, false)]
    public void IsProfileRequired_WithDifferentRoles_ShouldReturnExpectedResult(
        UserRole role,
        bool expected
    )
    {
        // Act
        var result = _userDomainService.IsProfileRequired(role);

        // Assert
        result.Should().Be(expected);
    }

    #endregion

    #region User Activation Rules

    [TestCase(UserStatus.Pending, UserRole.Teacher, true)]
    [TestCase(UserStatus.Pending, UserRole.Student, true)]
    [TestCase(UserStatus.Pending, UserRole.Admin, true)]
    [TestCase(UserStatus.Active, UserRole.Teacher, false)]
    [TestCase(UserStatus.Active, UserRole.Student, false)]
    [TestCase(UserStatus.Disabled, UserRole.Teacher, true)]
    [TestCase(UserStatus.Disabled, UserRole.Student, true)]
    [TestCase(UserStatus.Locked, UserRole.Teacher, true)]
    [TestCase(UserStatus.Locked, UserRole.Student, true)]
    [TestCase(UserStatus.Deleted, UserRole.Teacher, false)]
    [TestCase(UserStatus.Deleted, UserRole.Student, false)]
    [TestCase(UserStatus.Disabled, UserRole.Guest, false)]
    [TestCase(UserStatus.Locked, UserRole.Guest, false)]
    public void CanActivateUser_WithComplexScenarios_ShouldReturnExpectedResult(
        UserStatus currentStatus,
        UserRole role,
        bool expected
    )
    {
        // Act
        var result = _userDomainService.CanActivateUser(currentStatus, role);

        // Assert
        result.Should().Be(expected);
    }

    #endregion

    #region Domain Invariants

    [Test]
    public void UserDomainService_ShouldEnforceAdminPrivileges()
    {
        // Arrange
        var adminRole = UserRole.Admin;

        // Act & Assert - Admin should have access to all resources
        var resourceNames = new[]
        {
            "AdminPanel",
            "UserManagement",
            "SystemSettings",
            "TeacherResources",
            "StudentDashboard",
            "PublicContent",
            "ClassroomManagement",
        };

        foreach (var resourceName in resourceNames)
        {
            var result = _userDomainService.CanAccessResource(adminRole, resourceName);
            result.Should().BeTrue($"Admin should have access to {resourceName}");
        }
    }

    [Test]
    public void UserDomainService_ShouldEnforceGuestLimitations()
    {
        // Arrange
        var guestRole = UserRole.Guest;

        // Act & Assert - Guest should have limited access
        var restrictedResources = new[]
        {
            "AdminPanel",
            "UserManagement",
            "SystemSettings",
            "TeacherResources",
            "StudentDashboard",
            "ClassroomManagement",
            "CourseCreation",
        };

        foreach (var resourceName in restrictedResources)
        {
            var result = _userDomainService.CanAccessResource(guestRole, resourceName);
            result.Should().BeFalse($"Guest should not have access to {resourceName}");
        }

        // Guest should have access to public resources
        var publicResources = new[] { "PublicContent", "PublicCourses" };
        foreach (var resourceName in publicResources)
        {
            var result = _userDomainService.CanAccessResource(guestRole, resourceName);
            result.Should().BeTrue($"Guest should have access to {resourceName}");
        }
    }

    [Test]
    public void UserDomainService_ShouldEnforceRoleHierarchy()
    {
        // Arrange & Act & Assert
        // Admin can change any role (except to same role)
        _userDomainService
            .CanChangeRole(UserRole.Student, UserRole.Teacher, UserRole.Admin)
            .Should()
            .BeTrue();
        _userDomainService
            .CanChangeRole(UserRole.Teacher, UserRole.Staff, UserRole.Admin)
            .Should()
            .BeTrue();
        _userDomainService
            .CanChangeRole(UserRole.Staff, UserRole.Student, UserRole.Admin)
            .Should()
            .BeTrue();

        // Staff has limited privileges
        _userDomainService
            .CanChangeRole(UserRole.Student, UserRole.Teacher, UserRole.Staff)
            .Should()
            .BeFalse();
        _userDomainService
            .CanChangeRole(UserRole.Teacher, UserRole.Admin, UserRole.Staff)
            .Should()
            .BeFalse();

        // Teachers cannot change roles
        _userDomainService
            .CanChangeRole(UserRole.Student, UserRole.Staff, UserRole.Teacher)
            .Should()
            .BeFalse();
        _userDomainService
            .CanChangeRole(UserRole.Student, UserRole.Admin, UserRole.Teacher)
            .Should()
            .BeFalse();
    }

    [Test]
    public void UserDomainService_ShouldMaintainConsistentBehavior()
    {
        // Arrange
        var testCases = new[]
        {
            (UserRole.Teacher, "TeacherResources"),
            (UserRole.Student, "StudentDashboard"),
            (UserRole.Staff, "UserManagement"),
            (UserRole.Admin, "AdminPanel"),
        };

        // Act & Assert - Multiple calls should return consistent results
        foreach (var (role, resource) in testCases)
        {
            var firstCall = _userDomainService.CanAccessResource(role, resource);
            var secondCall = _userDomainService.CanAccessResource(role, resource);
            var thirdCall = _userDomainService.CanAccessResource(role, resource);

            firstCall.Should().Be(secondCall);
            secondCall.Should().Be(thirdCall);
        }
    }

    #endregion

    #region Edge Cases

    [Test]
    public void CanAccessResource_WithNullOrEmptyResourceName_ShouldReturnFalse()
    {
        // Act & Assert
        _userDomainService.CanAccessResource(UserRole.Admin, null!).Should().BeFalse();
        _userDomainService.CanAccessResource(UserRole.Admin, "").Should().BeFalse();
        _userDomainService.CanAccessResource(UserRole.Admin, "   ").Should().BeFalse();
    }

    [Test]
    public void CanChangeRole_WithInvalidRoleCombinations_ShouldHandleGracefully()
    {
        // Arrange
        var invalidRole = (UserRole)999; // Invalid enum value

        // Act & Assert - Should not throw exceptions
        var result1 = _userDomainService.CanChangeRole(
            invalidRole,
            UserRole.Student,
            UserRole.Admin
        );
        var result2 = _userDomainService.CanChangeRole(
            UserRole.Student,
            invalidRole,
            UserRole.Admin
        );
        var result3 = _userDomainService.CanChangeRole(
            UserRole.Student,
            UserRole.Teacher,
            invalidRole
        );

        result1.Should().BeFalse();
        result2.Should().BeFalse();
        result3.Should().BeFalse();
    }

    [Test]
    public void CanActivateUser_WithInvalidEnumValues_ShouldHandleGracefully()
    {
        // Arrange
        var invalidStatus = (UserStatus)999;
        var invalidRole = (UserRole)999;

        // Act & Assert - Should not throw exceptions
        var result1 = _userDomainService.CanActivateUser(invalidStatus, UserRole.Student);
        var result2 = _userDomainService.CanActivateUser(UserStatus.Pending, invalidRole);

        result1.Should().BeFalse();
        result2.Should().BeFalse();
    }

    #endregion
}
