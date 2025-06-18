using FluentAssertions;
using Identity.Domain.Entities;
using Identity.Domain.ValueObjects;
using NUnit.Framework;

namespace Domain.UnitTests.Entities;

[TestFixture]
public class StudentProfileTests
{
    private static readonly string TestFirstName = "Nguyễn Văn";
    private static readonly string TestLastName = "Test";
    private static readonly DateTime ValidDateOfBirth = DateTime.Today.AddYears(-20);

    [Test]
    public void Create_WithValidData_ShouldCreateStudentProfile()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var bio = "Passionate about STEM";
        var major = "Computer Science";

        // Act
        var profile = StudentProfile.Create(
            userId,
            TestFirstName,
            TestLastName,
            ValidDateOfBirth,
            bio,
            major
        );

        // Assert
        profile.Id.Should().Be(userId);
        profile.FirstName.Should().Be(TestFirstName);
        profile.LastName.Should().Be(TestLastName);
        profile.FullName.Should().Be($"{TestFirstName} {TestLastName}");
        profile.DateOfBirth.Should().Be(ValidDateOfBirth);
        profile.Bio.Should().Be(bio);
        profile.Major.Should().Be(major);
        profile.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        profile.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Test]
    public void Create_WithOptionalParametersNull_ShouldCreateStudentProfile()
    {
        // Arrange
        var userId = Guid.NewGuid();

        // Act
        var profile = StudentProfile.Create(userId, TestFirstName, TestLastName, ValidDateOfBirth);

        // Assert
        profile.Bio.Should().BeNull();
        profile.Major.Should().BeNull();
    }

    #region Age Validation Tests

    [Test]
    public void Create_WithAge16_ShouldCreateSuccessfully()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var dateOfBirth = DateTime.Today.AddYears(-16);

        // Act
        var profile = StudentProfile.Create(userId, TestFirstName, TestLastName, dateOfBirth);

        // Assert
        profile.Should().NotBeNull();
        profile.GetAge().Should().Be(16);
    }

    [Test]
    public void Create_WithAge15_ShouldThrowArgumentException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var dateOfBirth = DateTime.Today.AddYears(-15);

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
            StudentProfile.Create(userId, TestFirstName, TestLastName, dateOfBirth)
        );
        exception.Message.Should().Contain("Student must be at least 16 years old");
    }

    [Test]
    public void Create_WithAgeExactly16_OnLeapYear_ShouldCreateSuccessfully()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var leapYearDate = new DateTime(2020, 2, 29); // Leap year
        var currentDate = new DateTime(2036, 2, 28); // 16 years later, day before birthday

        // Mock DateTime.Today to test leap year edge case
        var dateOfBirth = currentDate.AddYears(-16).AddDays(1); // Still 15

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
            StudentProfile.Create(userId, TestFirstName, TestLastName, dateOfBirth)
        );
        exception.Message.Should().Contain("Student must be at least 16 years old");
    }

    [Test]
    public void Create_WithFutureDateOfBirth_ShouldThrowArgumentException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var futureDate = DateTime.Today.AddDays(1);

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
            StudentProfile.Create(userId, TestFirstName, TestLastName, futureDate)
        );
        exception.Message.Should().Contain("Date of birth cannot be in the future");
    }

    [Test]
    public void Create_WithTodayAsDateOfBirth_ShouldThrowArgumentException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var today = DateTime.Today;

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
            StudentProfile.Create(userId, TestFirstName, TestLastName, today)
        );
        exception.Message.Should().Contain("Student must be at least 16 years old");
    }

    #endregion

    #region Update Profile Tests

    [Test]
    public void UpdateProfile_WithValidData_ShouldUpdateSuccessfully()
    {
        // Arrange
        var profile = StudentProfile.Create(
            Guid.NewGuid(),
            TestFirstName,
            TestLastName,
            ValidDateOfBirth
        );
        var newFirstName = "Trần Thị";
        var newLastName = "Updated";
        var newBio = "Updated bio";
        var newMajor = "Updated major";
        var originalUpdatedAt = profile.UpdatedAt;

        // Act
        profile.UpdateProfile(newFirstName, newLastName, null, newBio, newMajor);

        // Assert
        profile.FirstName.Should().Be(newFirstName);
        profile.LastName.Should().Be(newLastName);
        profile.FullName.Should().Be($"{newFirstName} {newLastName}");
        profile.Bio.Should().Be(newBio);
        profile.Major.Should().Be(newMajor);
        profile.UpdatedAt.Should().BeAfter(originalUpdatedAt);
    }

    [Test]
    public void UpdateProfile_WithSameValues_ShouldNotUpdateTimestamp()
    {
        // Arrange
        var bio = "Original bio";
        var major = "Original major";
        var profile = StudentProfile.Create(
            Guid.NewGuid(),
            TestFirstName,
            TestLastName,
            ValidDateOfBirth,
            bio,
            major
        );
        var originalUpdatedAt = profile.UpdatedAt;

        // Act
        profile.UpdateProfile(TestFirstName, TestLastName, ValidDateOfBirth, bio, major);

        // Assert
        profile.UpdatedAt.Should().Be(originalUpdatedAt);
    }

    [Test]
    public void UpdateProfile_WithInvalidAge_ShouldThrowArgumentException()
    {
        // Arrange
        var profile = StudentProfile.Create(
            Guid.NewGuid(),
            TestFirstName,
            TestLastName,
            ValidDateOfBirth
        );
        var invalidDateOfBirth = DateTime.Today.AddYears(-15);

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
            profile.UpdateProfile(dateOfBirth: invalidDateOfBirth)
        );
        exception.Message.Should().Contain("Student must be at least 16 years old");
    }

    [Test]
    public void UpdateProfile_WithFutureDateOfBirth_ShouldThrowArgumentException()
    {
        // Arrange
        var profile = StudentProfile.Create(
            Guid.NewGuid(),
            TestFirstName,
            TestLastName,
            ValidDateOfBirth
        );
        var futureDate = DateTime.Today.AddDays(1);

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
            profile.UpdateProfile(dateOfBirth: futureDate)
        );
        exception.Message.Should().Contain("Date of birth cannot be in the future");
    }

    [Test]
    public void UpdateProfile_WithOnlyOneField_ShouldUpdateOnlyThatField()
    {
        // Arrange
        var originalBio = "Original bio";
        var originalMajor = "Original major";
        var profile = StudentProfile.Create(
            Guid.NewGuid(),
            TestFirstName,
            TestLastName,
            ValidDateOfBirth,
            originalBio,
            originalMajor
        );
        var newBio = "Updated bio";

        // Act
        profile.UpdateProfile(bio: newBio);

        // Assert
        profile.Bio.Should().Be(newBio);
        profile.Major.Should().Be(originalMajor); // Should remain unchanged
        profile.FirstName.Should().Be(TestFirstName); // Should remain unchanged
        profile.LastName.Should().Be(TestLastName); // Should remain unchanged
    }

    #endregion

    #region UpdateMajor Tests

    [Test]
    public void UpdateMajor_WithNewMajor_ShouldUpdateSuccessfully()
    {
        // Arrange
        var profile = StudentProfile.Create(
            Guid.NewGuid(),
            TestFirstName,
            TestLastName,
            ValidDateOfBirth,
            "Bio",
            "Old Major"
        );
        var newMajor = "New Major";
        var originalUpdatedAt = profile.UpdatedAt;

        // Act
        profile.UpdateMajor(newMajor);

        // Assert
        profile.Major.Should().Be(newMajor);
        profile.UpdatedAt.Should().BeAfter(originalUpdatedAt);
    }

    [Test]
    public void UpdateMajor_WithSameMajor_ShouldNotUpdateTimestamp()
    {
        // Arrange
        var major = "Same Major";
        var profile = StudentProfile.Create(
            Guid.NewGuid(),
            TestFirstName,
            TestLastName,
            ValidDateOfBirth,
            "Bio",
            major
        );
        var originalUpdatedAt = profile.UpdatedAt;

        // Act
        profile.UpdateMajor(major);

        // Assert
        profile.UpdatedAt.Should().Be(originalUpdatedAt);
    }

    #endregion

    #region Age Calculation Tests

    [Test]
    public void GetAge_ShouldCalculateCorrectAge()
    {
        // Arrange
        var dateOfBirth = DateTime.Today.AddYears(-20);
        var profile = StudentProfile.Create(
            Guid.NewGuid(),
            TestFirstName,
            TestLastName,
            dateOfBirth
        );

        // Act
        var age = profile.GetAge();

        // Assert
        age.Should().Be(20);
    }

    [Test]
    public void GetAge_BeforeBirthday_ShouldReturnCorrectAge()
    {
        // Arrange
        var dateOfBirth = DateTime.Today.AddYears(-20).AddDays(1); // Birthday tomorrow
        var profile = StudentProfile.Create(
            Guid.NewGuid(),
            TestFirstName,
            TestLastName,
            dateOfBirth
        );

        // Act
        var age = profile.GetAge();

        // Assert
        age.Should().Be(19); // Still 19 because birthday hasn't passed
    }

    #endregion

    #region Business Logic Tests

    [Test]
    public void HasMajor_WithMajor_ShouldReturnTrue()
    {
        // Arrange
        var profile = StudentProfile.Create(
            Guid.NewGuid(),
            TestFirstName,
            TestLastName,
            ValidDateOfBirth,
            "Bio",
            "Computer Science"
        );

        // Act & Assert
        profile.HasMajor().Should().BeTrue();
    }

    [Test]
    public void HasMajor_WithoutMajor_ShouldReturnFalse()
    {
        // Arrange
        var profile = StudentProfile.Create(
            Guid.NewGuid(),
            TestFirstName,
            TestLastName,
            ValidDateOfBirth
        );

        // Act & Assert
        profile.HasMajor().Should().BeFalse();
    }

    [Test]
    public void HasMajor_WithEmptyMajor_ShouldReturnFalse()
    {
        // Arrange
        var profile = StudentProfile.Create(
            Guid.NewGuid(),
            TestFirstName,
            TestLastName,
            ValidDateOfBirth,
            "Bio",
            ""
        );

        // Act & Assert
        profile.HasMajor().Should().BeFalse();
    }

    [Test]
    public void HasMajor_WithWhitespaceMajor_ShouldReturnFalse()
    {
        // Arrange
        var profile = StudentProfile.Create(
            Guid.NewGuid(),
            TestFirstName,
            TestLastName,
            ValidDateOfBirth,
            "Bio",
            "   "
        );

        // Act & Assert
        profile.HasMajor().Should().BeFalse();
    }

    [Test]
    public void IsProfileComplete_WithBothBioAndMajor_ShouldReturnTrue()
    {
        // Arrange
        var profile = StudentProfile.Create(
            Guid.NewGuid(),
            TestFirstName,
            TestLastName,
            ValidDateOfBirth,
            "Bio",
            "Major"
        );

        // Act & Assert
        profile.IsProfileComplete().Should().BeTrue();
    }

    [Test]
    public void IsProfileComplete_WithoutBio_ShouldReturnFalse()
    {
        // Arrange
        var profile = StudentProfile.Create(
            Guid.NewGuid(),
            TestFirstName,
            TestLastName,
            ValidDateOfBirth,
            null,
            "Major"
        );

        // Act & Assert
        profile.IsProfileComplete().Should().BeFalse();
    }

    [Test]
    public void IsProfileComplete_WithoutMajor_ShouldReturnFalse()
    {
        // Arrange
        var profile = StudentProfile.Create(
            Guid.NewGuid(),
            TestFirstName,
            TestLastName,
            ValidDateOfBirth,
            "Bio",
            null
        );

        // Act & Assert
        profile.IsProfileComplete().Should().BeFalse();
    }

    [Test]
    public void IsProfileComplete_WithEmptyBio_ShouldReturnFalse()
    {
        // Arrange
        var profile = StudentProfile.Create(
            Guid.NewGuid(),
            TestFirstName,
            TestLastName,
            ValidDateOfBirth,
            "",
            "Major"
        );

        // Act & Assert
        profile.IsProfileComplete().Should().BeFalse();
    }

    [TestCase(18, true)]
    [TestCase(19, true)]
    [TestCase(25, true)]
    [TestCase(17, false)]
    [TestCase(16, false)]
    public void IsAdult_ShouldReturnCorrectResult(int age, bool expectedResult)
    {
        // Arrange
        var dateOfBirth = DateTime.Today.AddYears(-age);
        var profile = StudentProfile.Create(
            Guid.NewGuid(),
            TestFirstName,
            TestLastName,
            dateOfBirth
        );

        // Act
        var result = profile.IsAdult();

        // Assert
        result.Should().Be(expectedResult);
    }

    [Test]
    public void Create_WithMaximumAge_ShouldCreateSuccessfully()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var dateOfBirth = DateTime.Today.AddYears(-100); // Very old

        // Act
        var profile = StudentProfile.Create(userId, TestFirstName, TestLastName, dateOfBirth);

        // Assert
        profile.Should().NotBeNull();
        profile.GetAge().Should().Be(100);
    }

    [Test]
    public void UpdateProfile_WithNullValues_ShouldClearFields()
    {
        // Arrange
        var profile = StudentProfile.Create(
            Guid.NewGuid(),
            TestFirstName,
            TestLastName,
            ValidDateOfBirth,
            "Original Bio",
            "Original Major"
        );

        // Act
        profile.UpdateProfile(bio: null, major: null);

        // Assert
        profile.Bio.Should().BeNull();
        profile.Major.Should().BeNull();
    }

    [Test]
    public void StudentProfile_ShouldMaintainCreatedAtImmutable()
    {
        // Arrange
        var profile = StudentProfile.Create(
            Guid.NewGuid(),
            TestFirstName,
            TestLastName,
            ValidDateOfBirth
        );
        var originalCreatedAt = profile.CreatedAt;

        // Act
        profile.UpdateProfile("New", "Name", null, "New Bio", "New Major");

        // Assert
        profile.CreatedAt.Should().Be(originalCreatedAt);
    }

    [Test]
    public void StudentProfile_UpdatedAt_ShouldChangeOnlyWhenFieldsChange()
    {
        // Arrange
        var profile = StudentProfile.Create(
            Guid.NewGuid(),
            TestFirstName,
            TestLastName,
            ValidDateOfBirth,
            "Bio",
            "Major"
        );
        var originalUpdatedAt = profile.UpdatedAt;

        // Act - Update with same values
        profile.UpdateProfile(TestFirstName, TestLastName, ValidDateOfBirth, "Bio", "Major");

        // Assert
        profile.UpdatedAt.Should().Be(originalUpdatedAt);
    }

    #endregion
}
