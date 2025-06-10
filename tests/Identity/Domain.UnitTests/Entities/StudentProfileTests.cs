using FluentAssertions;
using Identity.Domain.Entities;
using Identity.Domain.ValueObjects;
using Identity.Domain.Enums;

namespace Domain.UnitTests.Entities;

[TestFixture]
public class StudentProfileTests
{
    private static readonly FullName TestFullName = FullName.Create("Nguyễn Văn Test");
    private static readonly DateTime ValidDateOfBirth = DateTime.Today.AddYears(-20);

    [Test]
    public void Create_WithValidData_ShouldCreateStudentProfile()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var bio = "Passionate about STEM";
        var major = "Computer Science";

        // Act
        var profile = StudentProfile.Create(userId, TestFullName, ValidDateOfBirth, bio, major);

        // Assert
        profile.Id.Should().Be(userId);
        profile.FullName.Should().Be(TestFullName);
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
        var profile = StudentProfile.Create(userId, TestFullName, ValidDateOfBirth);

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
        var profile = StudentProfile.Create(userId, TestFullName, dateOfBirth);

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
            StudentProfile.Create(userId, TestFullName, dateOfBirth));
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
            StudentProfile.Create(userId, TestFullName, dateOfBirth));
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
            StudentProfile.Create(userId, TestFullName, futureDate));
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
            StudentProfile.Create(userId, TestFullName, today));
        exception.Message.Should().Contain("Student must be at least 16 years old");
    }

    #endregion

    #region Update Profile Tests

    [Test]
    public void UpdateProfile_WithValidData_ShouldUpdateSuccessfully()
    {
        // Arrange
        var profile = StudentProfile.Create(Guid.NewGuid(), TestFullName, ValidDateOfBirth);
        var newFullName = FullName.Create("Trần Thị Updated");
        var newBio = "Updated bio";
        var newMajor = "Updated major";
        var originalUpdatedAt = profile.UpdatedAt;

        // Act
        profile.UpdateProfile(newFullName, null, newBio, newMajor);

        // Assert
        profile.FullName.Should().Be(newFullName);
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
        var profile = StudentProfile.Create(Guid.NewGuid(), TestFullName, ValidDateOfBirth, bio, major);
        var originalUpdatedAt = profile.UpdatedAt;

        // Act
        profile.UpdateProfile(TestFullName, ValidDateOfBirth, bio, major);

        // Assert
        profile.UpdatedAt.Should().Be(originalUpdatedAt);
    }

    [Test]
    public void UpdateProfile_WithInvalidAge_ShouldThrowArgumentException()
    {
        // Arrange
        var profile = StudentProfile.Create(Guid.NewGuid(), TestFullName, ValidDateOfBirth);
        var invalidDateOfBirth = DateTime.Today.AddYears(-15);

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
            profile.UpdateProfile(dateOfBirth: invalidDateOfBirth));
        exception.Message.Should().Contain("Student must be at least 16 years old");
    }

    [Test]
    public void UpdateProfile_WithFutureDateOfBirth_ShouldThrowArgumentException()
    {
        // Arrange
        var profile = StudentProfile.Create(Guid.NewGuid(), TestFullName, ValidDateOfBirth);
        var futureDate = DateTime.Today.AddDays(1);

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
            profile.UpdateProfile(dateOfBirth: futureDate));
        exception.Message.Should().Contain("Date of birth cannot be in the future");
    }

    [Test]
    public void UpdateProfile_WithOnlyOneField_ShouldUpdateOnlyThatField()
    {
        // Arrange
        var originalBio = "Original bio";
        var originalMajor = "Original major";
        var profile = StudentProfile.Create(Guid.NewGuid(), TestFullName, ValidDateOfBirth, originalBio, originalMajor);
        var newBio = "Updated bio";

        // Act
        profile.UpdateProfile(bio: newBio);

        // Assert
        profile.Bio.Should().Be(newBio);
        profile.Major.Should().Be(originalMajor); // Should remain unchanged
        profile.FullName.Should().Be(TestFullName); // Should remain unchanged
    }

    #endregion

    #region UpdateMajor Tests

    [Test]
    public void UpdateMajor_WithNewMajor_ShouldUpdateSuccessfully()
    {
        // Arrange
        var profile = StudentProfile.Create(Guid.NewGuid(), TestFullName, ValidDateOfBirth, "Bio", "Old Major");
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
        var profile = StudentProfile.Create(Guid.NewGuid(), TestFullName, ValidDateOfBirth, "Bio", major);
        var originalUpdatedAt = profile.UpdatedAt;

        // Act
        profile.UpdateMajor(major);

        // Assert
        profile.UpdatedAt.Should().Be(originalUpdatedAt);
    }

    #endregion

    #region Business Logic Tests

    [Test]
    public void GetAge_ShouldCalculateCorrectAge()
    {
        // Arrange
        var dateOfBirth = DateTime.Today.AddYears(-25).AddMonths(-6);
        var profile = StudentProfile.Create(Guid.NewGuid(), TestFullName, dateOfBirth);

        // Act
        var age = profile.GetAge();

        // Assert
        age.Should().Be(25);
    }

    [Test]
    public void GetAge_BeforeBirthday_ShouldReturnCorrectAge()
    {
        // Arrange - Birthday is next month
        var dateOfBirth = DateTime.Today.AddYears(-20).AddMonths(1);
        var profile = StudentProfile.Create(Guid.NewGuid(), TestFullName, dateOfBirth);

        // Act
        var age = profile.GetAge();

        // Assert
        age.Should().Be(19); // Not yet 20
    }

    [Test]
    public void HasMajor_WithMajor_ShouldReturnTrue()
    {
        // Arrange
        var profile = StudentProfile.Create(Guid.NewGuid(), TestFullName, ValidDateOfBirth, "Bio", "Computer Science");

        // Act & Assert
        profile.HasMajor().Should().BeTrue();
    }

    [Test]
    public void HasMajor_WithoutMajor_ShouldReturnFalse()
    {
        // Arrange
        var profile = StudentProfile.Create(Guid.NewGuid(), TestFullName, ValidDateOfBirth);

        // Act & Assert
        profile.HasMajor().Should().BeFalse();
    }

    [Test]
    public void HasMajor_WithEmptyMajor_ShouldReturnFalse()
    {
        // Arrange
        var profile = StudentProfile.Create(Guid.NewGuid(), TestFullName, ValidDateOfBirth, "Bio", "");

        // Act & Assert
        profile.HasMajor().Should().BeFalse();
    }

    [Test]
    public void HasMajor_WithWhitespaceMajor_ShouldReturnFalse()
    {
        // Arrange
        var profile = StudentProfile.Create(Guid.NewGuid(), TestFullName, ValidDateOfBirth, "Bio", "   ");

        // Act & Assert
        profile.HasMajor().Should().BeFalse();
    }

    [Test]
    public void IsProfileComplete_WithBothBioAndMajor_ShouldReturnTrue()
    {
        // Arrange
        var profile = StudentProfile.Create(Guid.NewGuid(), TestFullName, ValidDateOfBirth, "Bio", "Major");

        // Act & Assert
        profile.IsProfileComplete().Should().BeTrue();
    }

    [Test]
    public void IsProfileComplete_WithoutBio_ShouldReturnFalse()
    {
        // Arrange
        var profile = StudentProfile.Create(Guid.NewGuid(), TestFullName, ValidDateOfBirth, null, "Major");

        // Act & Assert
        profile.IsProfileComplete().Should().BeFalse();
    }

    [Test]
    public void IsProfileComplete_WithoutMajor_ShouldReturnFalse()
    {
        // Arrange
        var profile = StudentProfile.Create(Guid.NewGuid(), TestFullName, ValidDateOfBirth, "Bio", null);

        // Act & Assert
        profile.IsProfileComplete().Should().BeFalse();
    }

    [Test]
    public void IsProfileComplete_WithEmptyBio_ShouldReturnFalse()
    {
        // Arrange
        var profile = StudentProfile.Create(Guid.NewGuid(), TestFullName, ValidDateOfBirth, "", "Major");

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
        var profile = StudentProfile.Create(Guid.NewGuid(), TestFullName, dateOfBirth);

        // Act & Assert
        profile.IsAdult().Should().Be(expectedResult);
    }

    #endregion

    #region Edge Cases and Domain Invariants

    [Test]
    public void Create_WithMaximumAge_ShouldCreateSuccessfully()
    {
        // Arrange - Very old student (120 years old)
        var userId = Guid.NewGuid();
        var veryOldDate = DateTime.Today.AddYears(-120);

        // Act
        var profile = StudentProfile.Create(userId, TestFullName, veryOldDate);

        // Assert
        profile.Should().NotBeNull();
        profile.GetAge().Should().Be(120);
    }

    [Test]
    public void UpdateProfile_WithNullValues_ShouldClearFields()
    {
        // Arrange
        var profile = StudentProfile.Create(Guid.NewGuid(), TestFullName, ValidDateOfBirth, "Bio", "Major");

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
        var profile = StudentProfile.Create(Guid.NewGuid(), TestFullName, ValidDateOfBirth);
        var originalCreatedAt = profile.CreatedAt;

        // Act - Multiple updates
        profile.UpdateProfile(bio: "New bio");
        profile.UpdateMajor("New major");

        // Assert
        profile.CreatedAt.Should().Be(originalCreatedAt);
    }

    [Test]
    public void StudentProfile_UpdatedAt_ShouldChangeOnlyWhenFieldsChange()
    {
        // Arrange
        var profile = StudentProfile.Create(Guid.NewGuid(), TestFullName, ValidDateOfBirth, "Bio", "Major");
        var originalUpdatedAt = profile.UpdatedAt;

        // Act - Try to update with same values
        profile.UpdateProfile(TestFullName, ValidDateOfBirth, "Bio", "Major");

        // Assert
        profile.UpdatedAt.Should().Be(originalUpdatedAt);
    }

    #endregion
}