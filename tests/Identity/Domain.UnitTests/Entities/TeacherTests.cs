using FluentAssertions;
using Identity.Domain.Entities;
using Identity.Domain.Enums;
using Identity.Domain.Events;

namespace Domain.UnitTests.Entities;

[TestFixture]
public class TeacherTests
{
    [Test]
    public void Create_WithValidData_ShouldCreateTeacherWithCorrectProperties()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var email = "teacher@test.com";
        var userName = "teacher1";
        var firstName = "John";
        var lastName = "Doe";
        var bio = "Experienced teacher";
        var specialization = "Mathematics";

        // Act
        var teacher = Teacher.Create(userId, email, userName, firstName, lastName, bio, specialization);

        // Assert
        teacher.Id.Should().Be(userId);
        teacher.Email.Should().Be(email);
        teacher.UserName.Should().Be(userName);
        teacher.FirstName.Should().Be(firstName);
        teacher.LastName.Should().Be(lastName);
        teacher.FullName.Should().Be($"{firstName} {lastName}");
        teacher.Bio.Should().Be(bio);
        teacher.Specialization.Should().Be(specialization);
        teacher.Role.Should().Be(UserRole.Teacher);
        teacher.Status.Should().Be(UserStatus.Pending);
        teacher.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        teacher.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Test]
    public void Create_WithOptionalParametersNull_ShouldCreateTeacherWithNullValues()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var email = "teacher@test.com";
        var userName = "teacher1";
        var firstName = "John";
        var lastName = "Doe";

        // Act
        var teacher = Teacher.Create(userId, email, userName, firstName, lastName);

        // Assert
        teacher.Bio.Should().BeNull();
        teacher.Specialization.Should().BeNull();
    }

    [Test]
    public void Create_ShouldAddUserCreatedEvent()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var email = "teacher@test.com";
        var userName = "teacher1";

        // Act
        var teacher = Teacher.Create(userId, email, userName, "John", "Doe");

        // Assert
        teacher.DomainEvents.Should().HaveCount(1);
        var domainEvent = teacher.DomainEvents.First() as UserCreatedEvent;
        domainEvent.Should().NotBeNull();
        domainEvent!.UserId.Should().Be(userId);
        domainEvent.Email.Should().Be(email);
        domainEvent.UserName.Should().Be(userName);
        domainEvent.UserType.Should().Be(UserRole.Teacher.ToString());
    }

    [Test]
    public void Create_WithEmptyFirstName_ShouldThrowArgumentException()
    {
        // Arrange
        var userId = Guid.NewGuid();

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
            Teacher.Create(userId, "teacher@test.com", "teacher1", "", "Doe")
        );
        exception.ParamName.Should().Be("firstName");
        exception.Message.Should().Contain("First name cannot be null or empty");
    }

    [Test]
    public void Create_WithNullFirstName_ShouldThrowArgumentException()
    {
        // Arrange
        var userId = Guid.NewGuid();

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
            Teacher.Create(userId, "teacher@test.com", "teacher1", null!, "Doe")
        );
        exception.ParamName.Should().Be("firstName");
    }

    [Test]
    public void Create_WithEmptyLastName_ShouldThrowArgumentException()
    {
        // Arrange
        var userId = Guid.NewGuid();

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
            Teacher.Create(userId, "teacher@test.com", "teacher1", "John", "")
        );
        exception.ParamName.Should().Be("lastName");
        exception.Message.Should().Contain("Last name cannot be null or empty");
    }

    [Test]
    public void Create_WithNullLastName_ShouldThrowArgumentException()
    {
        // Arrange
        var userId = Guid.NewGuid();

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
            Teacher.Create(userId, "teacher@test.com", "teacher1", "John", null!)
        );
        exception.ParamName.Should().Be("lastName");
    }

    [Test]
    public void Create_WithWhitespaceFirstName_ShouldThrowArgumentException()
    {
        // Arrange
        var userId = Guid.NewGuid();

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
            Teacher.Create(userId, "teacher@test.com", "teacher1", "   ", "Doe")
        );
        exception.ParamName.Should().Be("firstName");
    }

    [Test]
    public void Create_WithWhitespaceLastName_ShouldThrowArgumentException()
    {
        // Arrange
        var userId = Guid.NewGuid();

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
            Teacher.Create(userId, "teacher@test.com", "teacher1", "John", "   ")
        );
        exception.ParamName.Should().Be("lastName");
    }

    [Test]
    public void UpdateProfile_WithValidData_ShouldUpdateSuccessfully()
    {
        // Arrange
        var teacher = Teacher.Create(
            Guid.NewGuid(),
            "teacher@test.com",
            "teacher1",
            "John",
            "Doe"
        );
        var newFirstName = "Jane";
        var newLastName = "Smith";
        var newBio = "Updated bio";
        var newSpecialization = "Computer Science";
        var originalUpdatedAt = teacher.UpdatedAt;
        Thread.Sleep(10);

        // Act
        teacher.UpdateProfile(newFirstName, newLastName, newBio, newSpecialization);

        // Assert
        teacher.FirstName.Should().Be(newFirstName);
        teacher.LastName.Should().Be(newLastName);
        teacher.FullName.Should().Be($"{newFirstName} {newLastName}");
        teacher.Bio.Should().Be(newBio);
        teacher.Specialization.Should().Be(newSpecialization);
        teacher.UpdatedAt.Should().BeAfter(originalUpdatedAt);
    }

    [Test]
    public void UpdateProfile_WithSameValues_ShouldNotUpdateTimestamp()
    {
        // Arrange
        var bio = "Original bio";
        var specialization = "Original specialization";
        var teacher = Teacher.Create(
            Guid.NewGuid(),
            "teacher@test.com",
            "teacher1",
            "John",
            "Doe",
            bio,
            specialization
        );
        var originalUpdatedAt = teacher.UpdatedAt;
        Thread.Sleep(10);

        // Act
        teacher.UpdateProfile("John", "Doe", bio, specialization);

        // Assert
        teacher.UpdatedAt.Should().Be(originalUpdatedAt);
    }

    [Test]
    public void UpdateProfile_WithPartialUpdate_ShouldUpdateOnlySpecifiedFields()
    {
        // Arrange
        var originalBio = "Original bio";
        var originalSpecialization = "Original specialization";
        var teacher = Teacher.Create(
            Guid.NewGuid(),
            "teacher@test.com",
            "teacher1",
            "John",
            "Doe",
            originalBio,
            originalSpecialization
        );
        var newBio = "Updated bio";

        // Act - Pass all current values except the one we want to change
        teacher.UpdateProfile("John", "Doe", newBio, originalSpecialization);

        // Assert
        teacher.Bio.Should().Be(newBio);
        teacher.Specialization.Should().Be(originalSpecialization); // Should remain unchanged
        teacher.FirstName.Should().Be("John"); // Should remain unchanged
        teacher.LastName.Should().Be("Doe"); // Should remain unchanged
    }

    [Test]
    public void UpdateProfile_WithNullValues_ShouldClearFields()
    {
        // Arrange
        var teacher = Teacher.Create(
            Guid.NewGuid(),
            "teacher@test.com",
            "teacher1",
            "John",
            "Doe",
            "Bio",
            "Specialization"
        );

        // Act
        teacher.UpdateProfile(bio: null, specialization: null);

        // Assert
        teacher.Bio.Should().BeNull();
        teacher.Specialization.Should().BeNull();
    }

    [Test]
    public void UpdateSpecialization_WithNewSpecialization_ShouldUpdateSuccessfully()
    {
        // Arrange
        var teacher = Teacher.Create(
            Guid.NewGuid(),
            "teacher@test.com",
            "teacher1",
            "John",
            "Doe",
            "Bio",
            "Old Specialization"
        );
        var newSpecialization = "New Specialization";
        var originalUpdatedAt = teacher.UpdatedAt;
        Thread.Sleep(10);

        // Act
        teacher.UpdateSpecialization(newSpecialization);

        // Assert
        teacher.Specialization.Should().Be(newSpecialization);
        teacher.UpdatedAt.Should().BeAfter(originalUpdatedAt);
    }

    [Test]
    public void UpdateSpecialization_WithSameSpecialization_ShouldNotUpdateTimestamp()
    {
        // Arrange
        var specialization = "Same Specialization";
        var teacher = Teacher.Create(
            Guid.NewGuid(),
            "teacher@test.com",
            "teacher1",
            "John",
            "Doe",
            "Bio",
            specialization
        );
        var originalUpdatedAt = teacher.UpdatedAt;
        Thread.Sleep(10);

        // Act
        teacher.UpdateSpecialization(specialization);

        // Assert
        teacher.UpdatedAt.Should().Be(originalUpdatedAt);
    }

    [Test]
    public void UpdateSpecialization_WithNullValue_ShouldSetNull()
    {
        // Arrange
        var teacher = Teacher.Create(
            Guid.NewGuid(),
            "teacher@test.com",
            "teacher1",
            "John",
            "Doe",
            "Bio",
            "Specialization"
        );

        // Act
        teacher.UpdateSpecialization(null);

        // Assert
        teacher.Specialization.Should().BeNull();
    }

    [Test]
    public void HasSpecialization_WithSpecialization_ShouldReturnTrue()
    {
        // Arrange
        var teacher = Teacher.Create(
            Guid.NewGuid(),
            "teacher@test.com",
            "teacher1",
            "John",
            "Doe",
            "Bio",
            "Computer Science"
        );

        // Act & Assert
        teacher.HasSpecialization().Should().BeTrue();
    }

    [Test]
    public void HasSpecialization_WithoutSpecialization_ShouldReturnFalse()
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
        teacher.HasSpecialization().Should().BeFalse();
    }

    [Test]
    public void HasSpecialization_WithEmptySpecialization_ShouldReturnFalse()
    {
        // Arrange
        var teacher = Teacher.Create(
            Guid.NewGuid(),
            "teacher@test.com",
            "teacher1",
            "John",
            "Doe",
            "Bio",
            ""
        );

        // Act & Assert
        teacher.HasSpecialization().Should().BeFalse();
    }

    [Test]
    public void HasSpecialization_WithWhitespaceSpecialization_ShouldReturnFalse()
    {
        // Arrange
        var teacher = Teacher.Create(
            Guid.NewGuid(),
            "teacher@test.com",
            "teacher1",
            "John",
            "Doe",
            "Bio",
            "   "
        );

        // Act & Assert
        teacher.HasSpecialization().Should().BeFalse();
    }

    [Test]
    public void IsProfileComplete_WithBothBioAndSpecialization_ShouldReturnTrue()
    {
        // Arrange
        var teacher = Teacher.Create(
            Guid.NewGuid(),
            "teacher@test.com",
            "teacher1",
            "John",
            "Doe",
            "Bio",
            "Specialization"
        );

        // Act & Assert
        teacher.IsProfileComplete().Should().BeTrue();
    }

    [Test]
    public void IsProfileComplete_WithoutBio_ShouldReturnFalse()
    {
        // Arrange
        var teacher = Teacher.Create(
            Guid.NewGuid(),
            "teacher@test.com",
            "teacher1",
            "John",
            "Doe",
            null,
            "Specialization"
        );

        // Act & Assert
        teacher.IsProfileComplete().Should().BeFalse();
    }

    [Test]
    public void IsProfileComplete_WithoutSpecialization_ShouldReturnFalse()
    {
        // Arrange
        var teacher = Teacher.Create(
            Guid.NewGuid(),
            "teacher@test.com",
            "teacher1",
            "John",
            "Doe",
            "Bio",
            null
        );

        // Act & Assert
        teacher.IsProfileComplete().Should().BeFalse();
    }

    [Test]
    public void IsProfileComplete_WithEmptyBio_ShouldReturnFalse()
    {
        // Arrange
        var teacher = Teacher.Create(
            Guid.NewGuid(),
            "teacher@test.com",
            "teacher1",
            "John",
            "Doe",
            "",
            "Specialization"
        );

        // Act & Assert
        teacher.IsProfileComplete().Should().BeFalse();
    }

    [Test]
    public void IsProfileComplete_WithEmptySpecialization_ShouldReturnFalse()
    {
        // Arrange
        var teacher = Teacher.Create(
            Guid.NewGuid(),
            "teacher@test.com",
            "teacher1",
            "John",
            "Doe",
            "Bio",
            ""
        );

        // Act & Assert
        teacher.IsProfileComplete().Should().BeFalse();
    }

    [Test]
    public void Teacher_ShouldMaintainCreatedAtImmutable()
    {
        // Arrange
        var teacher = Teacher.Create(
            Guid.NewGuid(),
            "teacher@test.com",
            "teacher1",
            "John",
            "Doe"
        );
        var originalCreatedAt = teacher.CreatedAt;

        // Act
        teacher.UpdateProfile("Jane", "Smith", "New Bio", "New Specialization");

        // Assert
        teacher.CreatedAt.Should().Be(originalCreatedAt);
    }

    [Test]
    public void Teacher_WithComplexSpecializations_ShouldHandleCorrectly()
    {
        // Arrange
        var complexSpecialization = "Machine Learning, Artificial Intelligence, Data Science & Computer Vision";
        var teacher = Teacher.Create(
            Guid.NewGuid(),
            "teacher@test.com",
            "teacher1",
            "John",
            "Doe",
            "Bio",
            complexSpecialization
        );

        // Act & Assert
        teacher.Specialization.Should().Be(complexSpecialization);
        teacher.HasSpecialization().Should().BeTrue();
    }

    [Test]
    public void Teacher_WithVietnameseContent_ShouldHandleCorrectly()
    {
        // Arrange
        var vietnameseBio = "Giảng viên chuyên về Khoa học máy tính và Trí tuệ nhân tạo";
        var vietnameseSpecialization = "Khoa học dữ liệu và Học máy";
        var teacher = Teacher.Create(
            Guid.NewGuid(),
            "teacher@test.com",
            "teacher1",
            "Nguyễn Văn",
            "Giảng",
            vietnameseBio,
            vietnameseSpecialization
        );

        // Act & Assert
        teacher.Bio.Should().Be(vietnameseBio);
        teacher.Specialization.Should().Be(vietnameseSpecialization);
        teacher.FullName.Should().Be("Nguyễn Văn Giảng");
    }

    [Test]
    public void UpdateProfile_WithMultipleConsecutiveUpdates_ShouldMaintainConsistency()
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
        teacher.UpdateProfile(bio: "Bio 1");
        teacher.UpdateProfile(specialization: "Spec 1");
        teacher.UpdateProfile("Jane", "Smith", "Bio 2", "Spec 2");

        // Assert
        teacher.FirstName.Should().Be("Jane");
        teacher.LastName.Should().Be("Smith");
        teacher.Bio.Should().Be("Bio 2");
        teacher.Specialization.Should().Be("Spec 2");
        teacher.FullName.Should().Be("Jane Smith");
    }

    [Test]
    public void Teacher_InheritanceHierarchy_ShouldWorkCorrectly()
    {
        // Arrange & Act
        var teacher = Teacher.Create(
            Guid.NewGuid(),
            "teacher@test.com",
            "teacher1",
            "John",
            "Doe"
        );

        // Assert
        teacher.Should().BeAssignableTo<ApplicationUser>();
        teacher.Should().BeOfType<Teacher>();
        teacher.Role.Should().Be(UserRole.Teacher);
    }
}
