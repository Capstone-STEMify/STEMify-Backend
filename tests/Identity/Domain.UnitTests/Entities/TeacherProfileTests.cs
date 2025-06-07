using FluentAssertions;
using Identity.Domain.Entities;
using Identity.Domain.ValueObjects;

namespace Domain.UnitTests.Entities;

[TestFixture]
public class TeacherProfileTests
{
    private static readonly FullName TestFullName = FullName.Create("Nguyễn Văn Giáo");

    [Test]
    public void Create_WithValidData_ShouldCreateTeacherProfile()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var bio = "Experienced teacher with 10 years of experience";
        var specialization = "Mathematics";

        // Act
        var profile = TeacherProfile.Create(userId, TestFullName, bio, specialization);

        // Assert
        profile.Id.Should().Be(userId);
        profile.FullName.Should().Be(TestFullName);
        profile.Bio.Should().Be(bio);
        profile.Specialization.Should().Be(specialization);
        profile.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        profile.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Test]
    public void Create_WithMinimalData_ShouldCreateProfile()
    {
        // Arrange
        var userId = Guid.NewGuid();

        // Act
        var profile = TeacherProfile.Create(userId, TestFullName);

        // Assert
        profile.Id.Should().Be(userId);
        profile.FullName.Should().Be(TestFullName);
        profile.Bio.Should().BeNull();
        profile.Specialization.Should().BeNull();
    }

    [Test]
    public void UpdateProfile_WithNewFullName_ShouldUpdateCorrectly()
    {
        // Arrange
        var profile = TeacherProfile.Create(Guid.NewGuid(), TestFullName);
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
    public void UpdateProfile_WithNewBio_ShouldUpdateCorrectly()
    {
        // Arrange
        var profile = TeacherProfile.Create(Guid.NewGuid(), TestFullName);
        var newBio = "Updated bio with new information";

        // Act
        profile.UpdateProfile(bio: newBio);

        // Assert
        profile.Bio.Should().Be(newBio);
        profile.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Test]
    public void UpdateProfile_WithNewSpecialization_ShouldUpdateCorrectly()
    {
        // Arrange
        var profile = TeacherProfile.Create(Guid.NewGuid(), TestFullName);
        var newSpecialization = "Computer Science";

        // Act
        profile.UpdateProfile(specialization: newSpecialization);

        // Assert
        profile.Specialization.Should().Be(newSpecialization);
        profile.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Test]
    public void UpdateProfile_WithAllFields_ShouldUpdateCorrectly()
    {
        // Arrange
        var profile = TeacherProfile.Create(Guid.NewGuid(), TestFullName);
        var newFullName = FullName.Create("Lê Văn Hoàng");
        var newBio = "Expert in advanced mathematics";
        var newSpecialization = "Advanced Mathematics";

        // Act
        profile.UpdateProfile(newFullName, newBio, newSpecialization);

        // Assert
        profile.FullName.Should().Be(newFullName);
        profile.Bio.Should().Be(newBio);
        profile.Specialization.Should().Be(newSpecialization);
        profile.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Test]
    public void UpdateProfile_WithSameValues_ShouldNotUpdateTimestamp()
    {
        // Arrange
        var bio = "Same bio";
        var specialization = "Same specialization";
        var profile = TeacherProfile.Create(Guid.NewGuid(), TestFullName, bio, specialization);
        var originalUpdateTime = profile.UpdatedAt;
        Thread.Sleep(10); // Ensure time difference

        // Act
        profile.UpdateProfile(TestFullName, bio, specialization);

        // Assert
        profile.UpdatedAt.Should().Be(originalUpdateTime); // Should not change
    }

    [Test]
    public void UpdateProfile_WithNullValues_ShouldUpdateToNull()
    {
        // Arrange
        var profile = TeacherProfile.Create(Guid.NewGuid(), TestFullName, "Original bio", "Original specialization");

        // Act
        profile.UpdateProfile(bio: null, specialization: null);

        // Assert
        profile.Bio.Should().BeNull();
        profile.Specialization.Should().BeNull();
        profile.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Test]
    public void UpdateSpecialization_WithNewValue_ShouldUpdateSpecialization()
    {
        // Arrange
        var profile = TeacherProfile.Create(Guid.NewGuid(), TestFullName);
        var newSpecialization = "Physics";

        // Act
        profile.UpdateSpecialization(newSpecialization);

        // Assert
        profile.Specialization.Should().Be(newSpecialization);
        profile.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Test]
    public void UpdateSpecialization_WithSameValue_ShouldNotUpdateTimestamp()
    {
        // Arrange
        var specialization = "Mathematics";
        var profile = TeacherProfile.Create(Guid.NewGuid(), TestFullName, specialization: specialization);
        var originalUpdateTime = profile.UpdatedAt;
        Thread.Sleep(10); // Ensure time difference

        // Act
        profile.UpdateSpecialization(specialization);

        // Assert
        profile.UpdatedAt.Should().Be(originalUpdateTime); // Should not change
    }

    [Test]
    public void HasSpecialization_WhenSpecializationExists_ShouldReturnTrue()
    {
        // Arrange
        var profile = TeacherProfile.Create(Guid.NewGuid(), TestFullName, specialization: "Mathematics");

        // Act & Assert
        profile.HasSpecialization().Should().BeTrue();
    }

    [Test]
    [TestCase(null!)]
    [TestCase("")]
    [TestCase("   ")]
    public void HasSpecialization_WhenSpecializationNullOrEmpty_ShouldReturnFalse(string? specialization)
    {
        // Arrange
        var profile = TeacherProfile.Create(Guid.NewGuid(), TestFullName, specialization: specialization);

        // Act & Assert
        profile.HasSpecialization().Should().BeFalse();
    }

    [Test]
    public void IsProfileComplete_WhenBothBioAndSpecializationExist_ShouldReturnTrue()
    {
        // Arrange
        var profile = TeacherProfile.Create(Guid.NewGuid(), TestFullName, "Teacher bio", "Mathematics");

        // Act & Assert
        profile.IsProfileComplete().Should().BeTrue();
    }

    [Test]
    public void IsProfileComplete_WhenBioMissing_ShouldReturnFalse()
    {
        // Arrange
        var profile = TeacherProfile.Create(Guid.NewGuid(), TestFullName, null, "Mathematics");

        // Act & Assert
        profile.IsProfileComplete().Should().BeFalse();
    }

    [Test]
    public void IsProfileComplete_WhenSpecializationMissing_ShouldReturnFalse()
    {
        // Arrange
        var profile = TeacherProfile.Create(Guid.NewGuid(), TestFullName, "Teacher bio", null);

        // Act & Assert
        profile.IsProfileComplete().Should().BeFalse();
    }

    [Test]
    public void IsProfileComplete_WhenBothMissing_ShouldReturnFalse()
    {
        // Arrange
        var profile = TeacherProfile.Create(Guid.NewGuid(), TestFullName);

        // Act & Assert
        profile.IsProfileComplete().Should().BeFalse();
    }

    [Test]
    public void Create_WithVietnameseCharacters_ShouldHandleCorrectly()
    {
        // Arrange
        var fullName = FullName.Create("Nguyễn Thị Hương");
        var bio = "Giáo viên có kinh nghiệm 15 năm trong lĩnh vực toán học";
        var specialization = "Toán học ứng dụng";

        // Act
        var profile = TeacherProfile.Create(Guid.NewGuid(), fullName, bio, specialization);

        // Assert
        profile.FullName.Value.Should().Be("Nguyễn Thị Hương");
        profile.Bio.Should().Be(bio);
        profile.Specialization.Should().Be(specialization);
    }
} 