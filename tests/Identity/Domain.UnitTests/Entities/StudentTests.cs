using FluentAssertions;
using Identity.Domain.Entities;
using Identity.Domain.Enums;
using Identity.Domain.Events;

namespace Domain.UnitTests.Entities;

[TestFixture]
public class StudentTests
{
    [Test]
    public void Create_WithValidData_ShouldCreateStudentWithCorrectProperties()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var email = "student@test.com";
        var userName = "student1";
        var firstName = "Jane";
        var lastName = "Doe";
        var dateOfBirth = DateTime.Today.AddYears(-20);
        var bio = "Enthusiastic student";
        var major = "Computer Science";

        // Act
        var student = Student.Create(
            userId,
            email,
            userName,
            firstName,
            lastName,
            dateOfBirth,
            bio,
            major
        );

        // Assert
        student.Id.Should().Be(userId);
        student.Email.Should().Be(email);
        student.UserName.Should().Be(userName);
        student.FirstName.Should().Be(firstName);
        student.LastName.Should().Be(lastName);
        student.FullName.Should().Be($"{firstName} {lastName}");
        student.DateOfBirth.Should().Be(dateOfBirth);
        student.Bio.Should().Be(bio);
        student.Major.Should().Be(major);
        student.Role.Should().Be(UserRole.Student);
        student.Status.Should().Be(UserStatus.Pending);
        student.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        student.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Test]
    public void Create_WithOptionalParametersNull_ShouldCreateStudentWithNullValues()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var email = "student@test.com";
        var userName = "student1";
        var firstName = "Jane";
        var lastName = "Doe";
        var dateOfBirth = DateTime.Today.AddYears(-20);

        // Act
        var student = Student.Create(userId, email, userName, firstName, lastName, dateOfBirth);

        // Assert
        student.Bio.Should().BeNull();
        student.Major.Should().BeNull();
    }

    [Test]
    public void Create_ShouldAddUserCreatedEvent()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var email = "student@test.com";
        var userName = "student1";
        var dateOfBirth = DateTime.Today.AddYears(-20);

        // Act
        var student = Student.Create(userId, email, userName, "Jane", "Doe", dateOfBirth);

        // Assert
        student.DomainEvents.Should().HaveCount(1);
        var domainEvent = student.DomainEvents.First() as UserCreatedEvent;
        domainEvent.Should().NotBeNull();
        domainEvent!.UserId.Should().Be(userId);
        domainEvent.Email.Should().Be(email);
        domainEvent.UserName.Should().Be(userName);
        domainEvent.UserType.Should().Be(UserRole.Student.ToString());
    }

    [Test]
    public void Create_WithEmptyFirstName_ShouldThrowArgumentException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var dateOfBirth = DateTime.Today.AddYears(-20);

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
            Student.Create(userId, "student@test.com", "student1", "", "Doe", dateOfBirth)
        );
        exception.ParamName.Should().Be("firstName");
        exception.Message.Should().Contain("First name cannot be null or empty");
    }

    [Test]
    public void Create_WithNullFirstName_ShouldThrowArgumentException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var dateOfBirth = DateTime.Today.AddYears(-20);

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
            Student.Create(userId, "student@test.com", "student1", null!, "Doe", dateOfBirth)
        );
        exception.ParamName.Should().Be("firstName");
    }

    [Test]
    public void Create_WithEmptyLastName_ShouldThrowArgumentException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var dateOfBirth = DateTime.Today.AddYears(-20);

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
            Student.Create(userId, "student@test.com", "student1", "Jane", "", dateOfBirth)
        );
        exception.ParamName.Should().Be("lastName");
        exception.Message.Should().Contain("Last name cannot be null or empty");
    }

    [Test]
    public void Create_WithNullLastName_ShouldThrowArgumentException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var dateOfBirth = DateTime.Today.AddYears(-20);

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
            Student.Create(userId, "student@test.com", "student1", "Jane", null!, dateOfBirth)
        );
        exception.ParamName.Should().Be("lastName");
    }

    [Test]
    public void Create_WithAgeUnder16_ShouldThrowArgumentException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var dateOfBirth = DateTime.Today.AddYears(-15); // 15 years old

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
            Student.Create(userId, "student@test.com", "student1", "Jane", "Doe", dateOfBirth)
        );
        exception.ParamName.Should().Be("dateOfBirth");
        exception.Message.Should().Contain("Student must be at least 16 years old");
    }

    [Test]
    public void Create_WithFutureDateOfBirth_ShouldThrowArgumentException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var dateOfBirth = DateTime.Today.AddDays(1); // Future date

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
            Student.Create(userId, "student@test.com", "student1", "Jane", "Doe", dateOfBirth)
        );
        exception.ParamName.Should().Be("dateOfBirth");
        // The age check happens first, so we get the age error message
        exception.Message.Should().Contain("Student must be at least 16 years old");
    }

    [Test]
    public void Create_WithExactly16YearsOld_ShouldCreateSuccessfully()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var dateOfBirth = DateTime.Today.AddYears(-16);

        // Act
        var student = Student.Create(
            userId,
            "student@test.com",
            "student1",
            "Jane",
            "Doe",
            dateOfBirth
        );

        // Assert
        student.Should().NotBeNull();
        student.GetAge().Should().Be(16);
    }

    [Test]
    public void GetAge_ShouldCalculateCorrectAge()
    {
        // Arrange
        var dateOfBirth = DateTime.Today.AddYears(-20).AddMonths(-6);
        var student = Student.Create(
            Guid.NewGuid(),
            "student@test.com",
            "student1",
            "Jane",
            "Doe",
            dateOfBirth
        );

        // Act
        var age = student.GetAge();

        // Assert
        age.Should().Be(20);
    }

    [Test]
    public void GetAge_WithBirthdayNotYetThisYear_ShouldCalculateCorrectAge()
    {
        // Arrange
        var dateOfBirth = DateTime.Today.AddYears(-20).AddDays(1); // Birthday tomorrow
        var student = Student.Create(
            Guid.NewGuid(),
            "student@test.com",
            "student1",
            "Jane",
            "Doe",
            dateOfBirth
        );

        // Act
        var age = student.GetAge();

        // Assert
        age.Should().Be(19); // Should be 19 until birthday
    }

    [Test]
    public void UpdateProfile_WithValidData_ShouldUpdateSuccessfully()
    {
        // Arrange
        var student = Student.Create(
            Guid.NewGuid(),
            "student@test.com",
            "student1",
            "Jane",
            "Doe",
            DateTime.Today.AddYears(-20)
        );
        var newFirstName = "John";
        var newLastName = "Smith";
        var newDateOfBirth = DateTime.Today.AddYears(-21);
        var newBio = "Updated bio";
        var newMajor = "Computer Science";
        var originalUpdatedAt = student.UpdatedAt;
        Thread.Sleep(10);

        // Act
        student.UpdateProfile(newFirstName, newLastName, newDateOfBirth, newBio, newMajor);

        // Assert
        student.FirstName.Should().Be(newFirstName);
        student.LastName.Should().Be(newLastName);
        student.FullName.Should().Be($"{newFirstName} {newLastName}");
        student.DateOfBirth.Should().Be(newDateOfBirth);
        student.Bio.Should().Be(newBio);
        student.Major.Should().Be(newMajor);
        student.UpdatedAt.Should().BeAfter(originalUpdatedAt);
    }

    [Test]
    public void UpdateProfile_WithSameValues_ShouldNotUpdateTimestamp()
    {
        // Arrange
        var dateOfBirth = DateTime.Today.AddYears(-20);
        var bio = "Original bio";
        var major = "Original major";
        var student = Student.Create(
            Guid.NewGuid(),
            "student@test.com",
            "student1",
            "Jane",
            "Doe",
            dateOfBirth,
            bio,
            major
        );
        var originalUpdatedAt = student.UpdatedAt;
        Thread.Sleep(10);

        // Act
        student.UpdateProfile("Jane", "Doe", dateOfBirth, bio, major);

        // Assert
        student.UpdatedAt.Should().Be(originalUpdatedAt);
    }

    [Test]
    public void UpdateProfile_WithInvalidAge_ShouldThrowArgumentException()
    {
        // Arrange
        var student = Student.Create(
            Guid.NewGuid(),
            "student@test.com",
            "student1",
            "Jane",
            "Doe",
            DateTime.Today.AddYears(-20)
        );
        var invalidDateOfBirth = DateTime.Today.AddYears(-15); // Under 16

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
            student.UpdateProfile(dateOfBirth: invalidDateOfBirth)
        );
        exception.ParamName.Should().Be("dateOfBirth");
        exception.Message.Should().Contain("Student must be at least 16 years old");
    }

    [Test]
    public void UpdateProfile_WithFutureDateOfBirth_ShouldThrowArgumentException()
    {
        // Arrange
        var student = Student.Create(
            Guid.NewGuid(),
            "student@test.com",
            "student1",
            "Jane",
            "Doe",
            DateTime.Today.AddYears(-20)
        );
        var futureDateOfBirth = DateTime.Today.AddDays(1);

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
            student.UpdateProfile(dateOfBirth: futureDateOfBirth)
        );
        exception.ParamName.Should().Be("dateOfBirth");
        // The age check happens first, so we get the age error message
        exception.Message.Should().Contain("Student must be at least 16 years old");
    }

    [Test]
    public void UpdateProfile_WithPartialUpdate_ShouldUpdateOnlySpecifiedFields()
    {
        // Arrange
        var originalBio = "Original bio";
        var originalMajor = "Original major";
        var originalDateOfBirth = DateTime.Today.AddYears(-20);
        var student = Student.Create(
            Guid.NewGuid(),
            "student@test.com",
            "student1",
            "Jane",
            "Doe",
            originalDateOfBirth,
            originalBio,
            originalMajor
        );
        var newBio = "Updated bio";

        // Act - Pass all current values except the one we want to change
        student.UpdateProfile("Jane", "Doe", originalDateOfBirth, newBio, originalMajor);

        // Assert
        student.Bio.Should().Be(newBio);
        student.Major.Should().Be(originalMajor); // Should remain unchanged
        student.FirstName.Should().Be("Jane"); // Should remain unchanged
        student.LastName.Should().Be("Doe"); // Should remain unchanged
    }

    [Test]
    public void UpdateMajor_WithNewMajor_ShouldUpdateSuccessfully()
    {
        // Arrange
        var student = Student.Create(
            Guid.NewGuid(),
            "student@test.com",
            "student1",
            "Jane",
            "Doe",
            DateTime.Today.AddYears(-20),
            "Bio",
            "Old Major"
        );
        var newMajor = "New Major";
        var originalUpdatedAt = student.UpdatedAt;
        Thread.Sleep(10);

        // Act
        student.UpdateMajor(newMajor);

        // Assert
        student.Major.Should().Be(newMajor);
        student.UpdatedAt.Should().BeAfter(originalUpdatedAt);
    }

    [Test]
    public void UpdateMajor_WithSameMajor_ShouldNotUpdateTimestamp()
    {
        // Arrange
        var major = "Same Major";
        var student = Student.Create(
            Guid.NewGuid(),
            "student@test.com",
            "student1",
            "Jane",
            "Doe",
            DateTime.Today.AddYears(-20),
            "Bio",
            major
        );
        var originalUpdatedAt = student.UpdatedAt;
        Thread.Sleep(10);

        // Act
        student.UpdateMajor(major);

        // Assert
        student.UpdatedAt.Should().Be(originalUpdatedAt);
    }

    [Test]
    public void UpdateMajor_WithNullValue_ShouldSetNull()
    {
        // Arrange
        var student = Student.Create(
            Guid.NewGuid(),
            "student@test.com",
            "student1",
            "Jane",
            "Doe",
            DateTime.Today.AddYears(-20),
            "Bio",
            "Major"
        );

        // Act
        student.UpdateMajor(null);

        // Assert
        student.Major.Should().BeNull();
    }

    [Test]
    public void HasMajor_WithMajor_ShouldReturnTrue()
    {
        // Arrange
        var student = Student.Create(
            Guid.NewGuid(),
            "student@test.com",
            "student1",
            "Jane",
            "Doe",
            DateTime.Today.AddYears(-20),
            "Bio",
            "Computer Science"
        );

        // Act & Assert
        student.HasMajor().Should().BeTrue();
    }

    [Test]
    public void HasMajor_WithoutMajor_ShouldReturnFalse()
    {
        // Arrange
        var student = Student.Create(
            Guid.NewGuid(),
            "student@test.com",
            "student1",
            "Jane",
            "Doe",
            DateTime.Today.AddYears(-20)
        );

        // Act & Assert
        student.HasMajor().Should().BeFalse();
    }

    [Test]
    public void HasMajor_WithEmptyMajor_ShouldReturnFalse()
    {
        // Arrange
        var student = Student.Create(
            Guid.NewGuid(),
            "student@test.com",
            "student1",
            "Jane",
            "Doe",
            DateTime.Today.AddYears(-20),
            "Bio",
            ""
        );

        // Act & Assert
        student.HasMajor().Should().BeFalse();
    }

    [Test]
    public void HasMajor_WithWhitespaceMajor_ShouldReturnFalse()
    {
        // Arrange
        var student = Student.Create(
            Guid.NewGuid(),
            "student@test.com",
            "student1",
            "Jane",
            "Doe",
            DateTime.Today.AddYears(-20),
            "Bio",
            "   "
        );

        // Act & Assert
        student.HasMajor().Should().BeFalse();
    }

    [Test]
    public void IsProfileComplete_WithBothBioAndMajor_ShouldReturnTrue()
    {
        // Arrange
        var student = Student.Create(
            Guid.NewGuid(),
            "student@test.com",
            "student1",
            "Jane",
            "Doe",
            DateTime.Today.AddYears(-20),
            "Bio",
            "Major"
        );

        // Act & Assert
        student.IsProfileComplete().Should().BeTrue();
    }

    [Test]
    public void IsProfileComplete_WithoutBio_ShouldReturnFalse()
    {
        // Arrange
        var student = Student.Create(
            Guid.NewGuid(),
            "student@test.com",
            "student1",
            "Jane",
            "Doe",
            DateTime.Today.AddYears(-20),
            null,
            "Major"
        );

        // Act & Assert
        student.IsProfileComplete().Should().BeFalse();
    }

    [Test]
    public void IsProfileComplete_WithoutMajor_ShouldReturnFalse()
    {
        // Arrange
        var student = Student.Create(
            Guid.NewGuid(),
            "student@test.com",
            "student1",
            "Jane",
            "Doe",
            DateTime.Today.AddYears(-20),
            "Bio",
            null
        );

        // Act & Assert
        student.IsProfileComplete().Should().BeFalse();
    }

    [Test]
    public void IsAdult_WhenOver18_ShouldReturnTrue()
    {
        // Arrange
        var student = Student.Create(
            Guid.NewGuid(),
            "student@test.com",
            "student1",
            "Jane",
            "Doe",
            DateTime.Today.AddYears(-20)
        );

        // Act & Assert
        student.IsAdult().Should().BeTrue();
    }

    [Test]
    public void IsAdult_WhenUnder18_ShouldReturnFalse()
    {
        // Arrange
        var student = Student.Create(
            Guid.NewGuid(),
            "student@test.com",
            "student1",
            "Jane",
            "Doe",
            DateTime.Today.AddYears(-17)
        );

        // Act & Assert
        student.IsAdult().Should().BeFalse();
    }

    [Test]
    public void IsAdult_WhenExactly18_ShouldReturnTrue()
    {
        // Arrange
        var student = Student.Create(
            Guid.NewGuid(),
            "student@test.com",
            "student1",
            "Jane",
            "Doe",
            DateTime.Today.AddYears(-18)
        );

        // Act & Assert
        student.IsAdult().Should().BeTrue();
    }

    [Test]
    public void Student_ShouldMaintainCreatedAtImmutable()
    {
        // Arrange
        var student = Student.Create(
            Guid.NewGuid(),
            "student@test.com",
            "student1",
            "Jane",
            "Doe",
            DateTime.Today.AddYears(-20)
        );
        var originalCreatedAt = student.CreatedAt;

        // Act
        student.UpdateProfile(
            "John",
            "Smith",
            DateTime.Today.AddYears(-21),
            "New Bio",
            "New Major"
        );

        // Assert
        student.CreatedAt.Should().Be(originalCreatedAt);
    }

    [Test]
    public void Student_WithVietnameseContent_ShouldHandleCorrectly()
    {
        // Arrange
        var vietnameseBio = "Sinh viên chuyên về Khoa học máy tính";
        var vietnameseMajor = "Khoa học máy tính";
        var student = Student.Create(
            Guid.NewGuid(),
            "student@test.com",
            "student1",
            "Nguyễn Thị",
            "Học",
            DateTime.Today.AddYears(-20),
            vietnameseBio,
            vietnameseMajor
        );

        // Act & Assert
        student.Bio.Should().Be(vietnameseBio);
        student.Major.Should().Be(vietnameseMajor);
        student.FullName.Should().Be("Nguyễn Thị Học");
    }

    [Test]
    public void UpdateProfile_WithMultipleConsecutiveUpdates_ShouldMaintainConsistency()
    {
        // Arrange
        var student = Student.Create(
            Guid.NewGuid(),
            "student@test.com",
            "student1",
            "Jane",
            "Doe",
            DateTime.Today.AddYears(-20)
        );

        // Act
        student.UpdateProfile(bio: "Bio 1");
        student.UpdateProfile(major: "Major 1");
        student.UpdateProfile("John", "Smith", DateTime.Today.AddYears(-21), "Bio 2", "Major 2");

        // Assert
        student.FirstName.Should().Be("John");
        student.LastName.Should().Be("Smith");
        student.Bio.Should().Be("Bio 2");
        student.Major.Should().Be("Major 2");
        student.FullName.Should().Be("John Smith");
        student.GetAge().Should().Be(21);
    }

    [Test]
    public void Student_InheritanceHierarchy_ShouldWorkCorrectly()
    {
        // Arrange & Act
        var student = Student.Create(
            Guid.NewGuid(),
            "student@test.com",
            "student1",
            "Jane",
            "Doe",
            DateTime.Today.AddYears(-20)
        );

        // Assert
        student.Should().BeAssignableTo<ApplicationUser>();
        student.Should().BeOfType<Student>();
        student.Role.Should().Be(UserRole.Student);
    }
}
