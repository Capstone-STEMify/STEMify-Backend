using FluentAssertions;
using Identity.Domain.Entities;
using Identity.Domain.Enums;
using Identity.Domain.Events;

namespace Domain.UnitTests.Entities;

[TestFixture]
public class ApplicationUserTests
{
    [Test]
    public void Activate_FromPendingStatus_ShouldActivateUser()
    {
        // Arrange
        var teacher = Teacher.Create(
            Guid.NewGuid(),
            "teacher@test.com",
            "teacher1",
            "John",
            "Doe"
        );
        var activatedBy = "admin123";

        // Act
        teacher.Activate(activatedBy);

        // Assert
        teacher.Status.Should().Be(UserStatus.Active);
        teacher.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Test]
    public void Activate_ShouldAddUserActivatedEvent()
    {
        // Arrange
        var teacher = Teacher.Create(
            Guid.NewGuid(),
            "teacher@test.com",
            "teacher1",
            "John",
            "Doe"
        );
        var activatedBy = "admin123";

        // Act
        teacher.Activate(activatedBy);

        // Assert
        teacher.DomainEvents.Should().HaveCount(2); // UserCreated + UserActivated
        var activatedEvent = teacher.DomainEvents.OfType<UserActivatedEvent>().First();
        activatedEvent.UserId.Should().Be(teacher.Id);
        activatedEvent.Email.Should().Be("teacher@test.com");
        activatedEvent.ActivatedBy.Should().Be(activatedBy);
    }

    [Test]
    public void Activate_WhenAlreadyActive_ShouldBeIdempotent()
    {
        // Arrange
        var teacher = Teacher.Create(
            Guid.NewGuid(),
            "teacher@test.com",
            "teacher1",
            "John",
            "Doe"
        );
        teacher.Activate();
        var originalUpdateTime = teacher.UpdatedAt;
        Thread.Sleep(10); // Ensure time difference

        // Act
        teacher.Activate();

        // Assert
        teacher.Status.Should().Be(UserStatus.Active);
        teacher.UpdatedAt.Should().Be(originalUpdateTime); // Should not change
        teacher.DomainEvents.OfType<UserActivatedEvent>().Should().HaveCount(1); // Only one event
    }

    [Test]
    public void Activate_WhenDeleted_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var teacher = Teacher.Create(
            Guid.NewGuid(),
            "teacher@test.com",
            "teacher1",
            "John",
            "Doe"
        );
        // Simulate deleted status using reflection
        var statusProperty = typeof(ApplicationUser).GetProperty("Status");
        statusProperty!.SetValue(teacher, UserStatus.Deleted);

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => teacher.Activate());
        exception.Message.Should().Contain("Cannot activate deleted user");
    }

    [Test]
    public void Login_WhenActive_ShouldUpdateLastLoginTime()
    {
        // Arrange
        var teacher = Teacher.Create(
            Guid.NewGuid(),
            "teacher@test.com",
            "teacher1",
            "John",
            "Doe"
        );
        teacher.Activate();
        var ipAddress = "192.168.1.1";
        var userAgent = "Mozilla/5.0";

        // Act
        teacher.Login(ipAddress, userAgent);

        // Assert
        teacher.LastLoginAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        teacher.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Test]
    public void Login_ShouldAddUserLoggedInEvent()
    {
        // Arrange
        var teacher = Teacher.Create(
            Guid.NewGuid(),
            "teacher@test.com",
            "teacher1",
            "John",
            "Doe"
        );
        teacher.Activate();
        var ipAddress = "192.168.1.1";
        var userAgent = "Mozilla/5.0";

        // Act
        teacher.Login(ipAddress, userAgent);

        // Assert
        var loginEvent = teacher.DomainEvents.OfType<UserLoggedInEvent>().First();
        loginEvent.UserId.Should().Be(teacher.Id);
        loginEvent.Email.Should().Be("teacher@test.com");
        loginEvent.IpAddress.Should().Be(ipAddress);
        loginEvent.UserAgent.Should().Be(userAgent);
    }

    [Test]
    public void Login_WhenNotActive_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var teacher = Teacher.Create(
            Guid.NewGuid(),
            "teacher@test.com",
            "teacher1",
            "John",
            "Doe"
        );
        // User is Pending by default

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() => teacher.Login());
        exception.Message.Should().Contain("Only active users can log in");
    }

    [Test]
    public void DeactivateUser_WhenActive_ShouldDeactivateUser()
    {
        // Arrange
        var teacher = Teacher.Create(
            Guid.NewGuid(),
            "teacher@test.com",
            "teacher1",
            "John",
            "Doe"
        );
        teacher.Activate();

        // Act
        teacher.DeactivateUser();

        // Assert
        teacher.Status.Should().Be(UserStatus.Disabled);
        teacher.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Test]
    public void DeactivateUser_WhenAlreadyDisabled_ShouldBeIdempotent()
    {
        // Arrange
        var teacher = Teacher.Create(
            Guid.NewGuid(),
            "teacher@test.com",
            "teacher1",
            "John",
            "Doe"
        );
        teacher.DeactivateUser();
        var originalUpdateTime = teacher.UpdatedAt;
        Thread.Sleep(10);

        // Act
        teacher.DeactivateUser();

        // Assert
        teacher.Status.Should().Be(UserStatus.Disabled);
        teacher.UpdatedAt.Should().Be(originalUpdateTime); // Should not change
    }

    [Test]
    public void ConfirmEmail_WhenNotConfirmed_ShouldConfirmEmail()
    {
        // Arrange
        var teacher = Teacher.Create(
            Guid.NewGuid(),
            "teacher@test.com",
            "teacher1",
            "John",
            "Doe"
        );

        // Act
        teacher.ConfirmEmail();

        // Assert
        teacher.EmailConfirmedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        teacher.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Test]
    public void ConfirmEmail_WhenAlreadyConfirmed_ShouldBeIdempotent()
    {
        // Arrange
        var teacher = Teacher.Create(
            Guid.NewGuid(),
            "teacher@test.com",
            "teacher1",
            "John",
            "Doe"
        );
        teacher.ConfirmEmail();
        var originalConfirmedAt = teacher.EmailConfirmedAt;
        var originalUpdateTime = teacher.UpdatedAt;
        Thread.Sleep(10);

        // Act
        teacher.ConfirmEmail();

        // Assert
        teacher.EmailConfirmedAt.Should().Be(originalConfirmedAt);
        teacher.UpdatedAt.Should().Be(originalUpdateTime);
    }

    [Test]
    public void IsActive_WhenStatusActive_ShouldReturnTrue()
    {
        // Arrange
        var teacher = Teacher.Create(
            Guid.NewGuid(),
            "teacher@test.com",
            "teacher1",
            "John",
            "Doe"
        );
        teacher.Activate();

        // Act & Assert
        teacher.IsActive().Should().BeTrue();
    }

    [Test]
    public void IsActive_WhenStatusNotActive_ShouldReturnFalse()
    {
        // Arrange
        var teacher = Teacher.Create(
            Guid.NewGuid(),
            "teacher@test.com",
            "teacher1",
            "John",
            "Doe"
        );
        // Status is Pending by default

        // Act & Assert
        teacher.IsActive().Should().BeFalse();
    }

    [Test]
    public void IsEmailConfirmed_WhenEmailConfirmedAtIsNull_ShouldReturnFalse()
    {
        // Arrange
        var teacher = Teacher.Create(
            Guid.NewGuid(),
            "teacher@test.com",
            "teacher1",
            "John",
            "Doe"
        );

        // Act & Assert
        teacher.IsEmailConfirmed().Should().BeFalse();
    }

    [Test]
    public void IsEmailConfirmed_WhenEmailConfirmedAtHasValue_ShouldReturnTrue()
    {
        // Arrange
        var teacher = Teacher.Create(
            Guid.NewGuid(),
            "teacher@test.com",
            "teacher1",
            "John",
            "Doe"
        );
        teacher.ConfirmEmail();

        // Act & Assert
        teacher.IsEmailConfirmed().Should().BeTrue();
    }

    [Test]
    public void CanLogin_WhenActiveAndEmailConfirmed_ShouldReturnTrue()
    {
        // Arrange
        var teacher = Teacher.Create(
            Guid.NewGuid(),
            "teacher@test.com",
            "teacher1",
            "John",
            "Doe"
        );
        teacher.Activate();
        teacher.ConfirmEmail();

        // Act & Assert
        teacher.CanLogin().Should().BeTrue();
    }

    [Test]
    public void CanLogin_WhenNotActive_ShouldReturnFalse()
    {
        // Arrange
        var teacher = Teacher.Create(
            Guid.NewGuid(),
            "teacher@test.com",
            "teacher1",
            "John",
            "Doe"
        );
        teacher.ConfirmEmail();

        // Act & Assert
        teacher.CanLogin().Should().BeFalse();
    }

    [Test]
    public void CanLogin_WhenEmailNotConfirmed_ShouldReturnFalse()
    {
        // Arrange
        var teacher = Teacher.Create(
            Guid.NewGuid(),
            "teacher@test.com",
            "teacher1",
            "John",
            "Doe"
        );
        teacher.Activate();

        // Act & Assert
        teacher.CanLogin().Should().BeFalse();
    }

    [Test]
    public void UpdateTimestamp_ShouldUpdateUpdatedAt()
    {
        // Arrange
        var teacher = Teacher.Create(
            Guid.NewGuid(),
            "teacher@test.com",
            "teacher1",
            "John",
            "Doe"
        );
        var originalUpdateTime = teacher.UpdatedAt;
        Thread.Sleep(10);

        // Act
        teacher.UpdateTimestamp();

        // Assert
        teacher.UpdatedAt.Should().BeAfter(originalUpdateTime);
    }

    [Test]
    public void ClearDomainEvents_ShouldRemoveAllEvents()
    {
        // Arrange
        var teacher = Teacher.Create(
            Guid.NewGuid(),
            "teacher@test.com",
            "teacher1",
            "John",
            "Doe"
        );
        teacher.Activate();
        teacher.DomainEvents.Should().HaveCount(2);

        // Act
        teacher.ClearDomainEvents();

        // Assert
        teacher.DomainEvents.Should().BeEmpty();
    }
}