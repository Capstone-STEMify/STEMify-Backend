using FluentAssertions;
using Identity.Domain.Entities;
using Identity.Domain.ValueObjects;

namespace Domain.UnitTests.Entities;

[TestFixture]
public class StudentProfileTests
{
    private static readonly FullName TestFullName = FullName.Create("Nguyễn Văn Học");
    private static readonly DateTime ValidDateOfBirth = DateTime.Today.AddYears(-20); // 20 years old

    [Test]
    public void Create_WithValidData_ShouldCreateStudentProfile()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var bio = "Enthusiastic student";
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
    public void Create_WithMinimalData_ShouldCreateProfile()
    {
        // Arrange
        var userId = Guid.NewGuid();

        // Act
        var profile = StudentProfile.Create(userId, TestFullName, ValidDateOfBirth);

        // Assert
        profile.Id.Should().Be(userId);
        profile.FullName.Should().Be(TestFullName);
        profile.DateOfBirth.Should().Be(ValidDateOfBirth);
        profile.Bio.Should().BeNull();
        profile.Major.Should().BeNull();
    }

    [Test]
    public void Create_WithDateOfBirthUnder16_ShouldThrowArgumentException()
    {
        // Arrange
        var fullName = FullName.Create("Nguyễn Văn An");
        var dateOfBirth = DateTime.Today.AddYears(-15); // 15 years old

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
            StudentProfile.Create(Guid.NewGuid(), fullName, dateOfBirth));

        exception.Message.Should().Contain("Student must be at least 16 years old");
        exception.ParamName.Should().Be("dateOfBirth");
    }

    [Test]
    public void Create_WithDateOfBirthInFuture_ShouldThrowArgumentException()
    {
        // Arrange
        var fullName = FullName.Create("Nguyễn Văn An");
        var dateOfBirth = DateTime.Today.AddDays(1); // Tomorrow

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
            StudentProfile.Create(Guid.NewGuid(), fullName, dateOfBirth));

        // Future dates will result in negative age, so it fails at age check first
        exception.Message.Should().Contain("Student must be at least 16 years old");
        exception.ParamName.Should().Be("dateOfBirth");
    }

    [Test]
    public void UpdateProfile_WithNewFullName_ShouldUpdateCorrectly()
    {
        // Arrange
        var profile = StudentProfile.Create(Guid.NewGuid(), TestFullName, ValidDateOfBirth);
        var newFullName = FullName.Create("Trần Thị Minh");
        var originalUpdateTime = profile.UpdatedAt;
        Thread.Sleep(10); // Ensure time difference

        // Act
        profile.UpdateProfile(newFullName);

        // Assert
        profile.FullName.Should().Be(newFullName);
        profile.UpdatedAt.Should().BeAfter(originalUpdateTime);
    }

    [Test]
    public void UpdateProfile_WithNewDateOfBirth_ShouldUpdateCorrectly()
    {
        // Arrange
        var profile = StudentProfile.Create(Guid.NewGuid(), TestFullName, ValidDateOfBirth);
        var newDateOfBirth = DateTime.Today.AddYears(-18);

        // Act
        profile.UpdateProfile(dateOfBirth: newDateOfBirth);

        // Assert
        profile.DateOfBirth.Should().Be(newDateOfBirth);
        profile.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Test]
    public void UpdateProfile_WithNewBio_ShouldUpdateCorrectly()
    {
        // Arrange
        var profile = StudentProfile.Create(Guid.NewGuid(), TestFullName, ValidDateOfBirth);
        var newBio = "Updated bio with new information";

        // Act
        profile.UpdateProfile(bio: newBio);

        // Assert
        profile.Bio.Should().Be(newBio);
        profile.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Test]
    public void UpdateProfile_WithNewMajor_ShouldUpdateCorrectly()
    {
        // Arrange
        var profile = StudentProfile.Create(Guid.NewGuid(), TestFullName, ValidDateOfBirth);
        var newMajor = "Engineering";

        // Act
        profile.UpdateProfile(major: newMajor);

        // Assert
        profile.Major.Should().Be(newMajor);
        profile.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Test]
    public void UpdateProfile_WithAllFields_ShouldUpdateCorrectly()
    {
        // Arrange
        var profile = StudentProfile.Create(Guid.NewGuid(), TestFullName, ValidDateOfBirth);
        var newFullName = FullName.Create("Lê Văn Hoàng");
        var newDateOfBirth = DateTime.Today.AddYears(-19);
        var newBio = "Expert in mathematics";
        var newMajor = "Mathematics";

        // Act
        profile.UpdateProfile(newFullName, newDateOfBirth, newBio, newMajor);

        // Assert
        profile.FullName.Should().Be(newFullName);
        profile.DateOfBirth.Should().Be(newDateOfBirth);
        profile.Bio.Should().Be(newBio);
        profile.Major.Should().Be(newMajor);
        profile.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Test]
    public void UpdateProfile_WithSameValues_ShouldNotUpdateTimestamp()
    {
        // Arrange
        var bio = "Same bio";
        var major = "Same major";
        var profile = StudentProfile.Create(Guid.NewGuid(), TestFullName, ValidDateOfBirth, bio, major);
        var originalUpdateTime = profile.UpdatedAt;
        Thread.Sleep(10); // Ensure time difference

        // Act
        profile.UpdateProfile(TestFullName, ValidDateOfBirth, bio, major);

        // Assert
        profile.UpdatedAt.Should().Be(originalUpdateTime); // Should not change
    }

    [Test]
    public void UpdateProfile_WithInvalidDateOfBirth_ShouldThrowArgumentException()
    {
        // Arrange
        var fullName = FullName.Create("Nguyễn Văn An");
        var validDateOfBirth = DateTime.Today.AddYears(-20);
        var profile = StudentProfile.Create(Guid.NewGuid(), fullName, validDateOfBirth);

        var invalidDateOfBirth = DateTime.Today.AddYears(-15); // 15 years old

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
            profile.UpdateProfile(dateOfBirth: invalidDateOfBirth));

        exception.Message.Should().Contain("Student must be at least 16 years old");
        exception.ParamName.Should().Be("dateOfBirth");
    }

    [Test]
    public void UpdateMajor_WithNewValue_ShouldUpdateMajor()
    {
        // Arrange
        var profile = StudentProfile.Create(Guid.NewGuid(), TestFullName, ValidDateOfBirth);
        var newMajor = "Physics";

        // Act
        profile.UpdateMajor(newMajor);

        // Assert
        profile.Major.Should().Be(newMajor);
        profile.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Test]
    public void UpdateMajor_WithSameValue_ShouldNotUpdateTimestamp()
    {
        // Arrange
        var major = "Computer Science";
        var profile = StudentProfile.Create(Guid.NewGuid(), TestFullName, ValidDateOfBirth, major: major);
        var originalUpdateTime = profile.UpdatedAt;
        Thread.Sleep(10); // Ensure time difference

        // Act
        profile.UpdateMajor(major);

        // Assert
        profile.UpdatedAt.Should().Be(originalUpdateTime); // Should not change
    }

    [Test]
    public void GetAge_ShouldCalculateCorrectAge()
    {
        // Arrange
        var birthDate = DateTime.Today.AddYears(-20).AddDays(-100); // 20 years and some days old
        var profile = StudentProfile.Create(Guid.NewGuid(), TestFullName, birthDate);

        // Act
        var age = profile.GetAge();

        // Assert
        age.Should().Be(20);
    }

    [Test]
    public void GetAge_OnBirthday_ShouldCalculateCorrectAge()
    {
        // Arrange
        var birthDate = DateTime.Today.AddYears(-18); // Exactly 18 years old today
        var profile = StudentProfile.Create(Guid.NewGuid(), TestFullName, birthDate);

        // Act
        var age = profile.GetAge();

        // Assert
        age.Should().Be(18);
    }

    [Test]
    public void IsAdult_WhenAgeIs18OrMore_ShouldReturnTrue()
    {
        // Arrange
        var birthDate = DateTime.Today.AddYears(-18); // Exactly 18
        var profile = StudentProfile.Create(Guid.NewGuid(), TestFullName, birthDate);

        // Act & Assert
        profile.IsAdult().Should().BeTrue();
    }

    [Test]
    public void IsAdult_WhenAgeIsUnder18_ShouldReturnFalse()
    {
        // Arrange
        var birthDate = DateTime.Today.AddYears(-17); // 17 years old
        var profile = StudentProfile.Create(Guid.NewGuid(), TestFullName, birthDate);

        // Act & Assert
        profile.IsAdult().Should().BeFalse();
    }

    [Test]
    public void HasMajor_WhenMajorExists_ShouldReturnTrue()
    {
        // Arrange
        var profile = StudentProfile.Create(Guid.NewGuid(), TestFullName, ValidDateOfBirth, major: "Computer Science");

        // Act & Assert
        profile.HasMajor().Should().BeTrue();
    }

    [Test]
    [TestCase(null!)]
    [TestCase("")]
    [TestCase("   ")]
    public void HasMajor_WhenMajorNullOrEmpty_ShouldReturnFalse(string? major)
    {
        // Arrange
        var profile = StudentProfile.Create(Guid.NewGuid(), TestFullName, ValidDateOfBirth, major: major);

        // Act & Assert
        profile.HasMajor().Should().BeFalse();
    }

    [Test]
    public void IsProfileComplete_WhenBothBioAndMajorExist_ShouldReturnTrue()
    {
        // Arrange
        var profile = StudentProfile.Create(Guid.NewGuid(), TestFullName, ValidDateOfBirth, "Student bio", "Computer Science");

        // Act & Assert
        profile.IsProfileComplete().Should().BeTrue();
    }

    [Test]
    public void IsProfileComplete_WhenBioMissing_ShouldReturnFalse()
    {
        // Arrange
        var profile = StudentProfile.Create(Guid.NewGuid(), TestFullName, ValidDateOfBirth, null, "Computer Science");

        // Act & Assert
        profile.IsProfileComplete().Should().BeFalse();
    }

    [Test]
    public void IsProfileComplete_WhenMajorMissing_ShouldReturnFalse()
    {
        // Arrange
        var profile = StudentProfile.Create(Guid.NewGuid(), TestFullName, ValidDateOfBirth, "Student bio", null);

        // Act & Assert
        profile.IsProfileComplete().Should().BeFalse();
    }

    [Test]
    public void IsProfileComplete_WhenBothMissing_ShouldReturnFalse()
    {
        // Arrange
        var profile = StudentProfile.Create(Guid.NewGuid(), TestFullName, ValidDateOfBirth);

        // Act & Assert
        profile.IsProfileComplete().Should().BeFalse();
    }

    [Test]
    public void Create_WithMinimumAge16_ShouldSucceed()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var minimumAgeDate = DateTime.Today.AddYears(-16); // Exactly 16 years old

        // Act
        var profile = StudentProfile.Create(userId, TestFullName, minimumAgeDate);

        // Assert
        profile.GetAge().Should().Be(16);
    }

    [Test]
    public void Create_WithVietnameseCharacters_ShouldHandleCorrectly()
    {
        // Arrange
        var fullName = FullName.Create("Nguyễn Thị Hoa");
        var bio = "Học sinh chăm chỉ và năng động";
        var major = "Khoa học máy tính";
        var dateOfBirth = DateTime.Today.AddYears(-19);

        // Act
        var profile = StudentProfile.Create(Guid.NewGuid(), fullName, dateOfBirth, bio, major);

        // Assert
        profile.FullName.Value.Should().Be("Nguyễn Thị Hoa");
        profile.Bio.Should().Be(bio);
        profile.Major.Should().Be(major);
    }
}