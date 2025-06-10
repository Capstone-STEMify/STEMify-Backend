using FluentAssertions;
using Identity.Domain.Entities;
using Identity.Domain.ValueObjects;

namespace Domain.UnitTests.Entities;

[TestFixture]
public class TeacherProfileTests
{
    private static readonly FullName TestFullName = FullName.Create("Dr. Nguyễn Văn Giảng");

    [Test]
    public void Create_WithValidData_ShouldCreateTeacherProfile()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var bio = "Experienced educator with 10+ years in STEM";
        var specialization = "Computer Science & AI";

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
    public void Create_WithOptionalParametersNull_ShouldCreateTeacherProfile()
    {
        // Arrange
        var userId = Guid.NewGuid();

        // Act
        var profile = TeacherProfile.Create(userId, TestFullName);

        // Assert
        profile.Bio.Should().BeNull();
        profile.Specialization.Should().BeNull();
    }

    [Test]
    public void Create_WithEmptyStrings_ShouldCreateWithEmptyValues()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var bio = "";
        var specialization = "";

        // Act
        var profile = TeacherProfile.Create(userId, TestFullName, bio, specialization);

        // Assert
        profile.Bio.Should().Be(bio);
        profile.Specialization.Should().Be(specialization);
    }

    #region Update Profile Tests

    [Test]
    public void UpdateProfile_WithValidData_ShouldUpdateSuccessfully()
    {
        // Arrange
        var profile = TeacherProfile.Create(Guid.NewGuid(), TestFullName);
        var newFullName = FullName.Create("Prof. Trần Thị Updated");
        var newBio = "Updated bio with new achievements";
        var newSpecialization = "Machine Learning & Data Science";
        var originalUpdatedAt = profile.UpdatedAt;

        // Act
        profile.UpdateProfile(newFullName, newBio, newSpecialization);

        // Assert
        profile.FullName.Should().Be(newFullName);
        profile.Bio.Should().Be(newBio);
        profile.Specialization.Should().Be(newSpecialization);
        profile.UpdatedAt.Should().BeAfter(originalUpdatedAt);
    }

    [Test]
    public void UpdateProfile_WithSameValues_ShouldNotUpdateTimestamp()
    {
        // Arrange
        var bio = "Original bio";
        var specialization = "Original specialization";
        var profile = TeacherProfile.Create(Guid.NewGuid(), TestFullName, bio, specialization);
        var originalUpdatedAt = profile.UpdatedAt;

        // Act
        profile.UpdateProfile(TestFullName, bio, specialization);

        // Assert
        profile.UpdatedAt.Should().Be(originalUpdatedAt);
    }

    [Test]
    public void UpdateProfile_WithOnlyOneField_ShouldUpdateOnlyThatField()
    {
        // Arrange
        var originalBio = "Original bio";
        var originalSpecialization = "Original specialization";
        var profile = TeacherProfile.Create(Guid.NewGuid(), TestFullName, originalBio, originalSpecialization);
        var newBio = "Updated bio";

        // Act
        profile.UpdateProfile(bio: newBio);

        // Assert
        profile.Bio.Should().Be(newBio);
        profile.Specialization.Should().Be(originalSpecialization); // Should remain unchanged
        profile.FullName.Should().Be(TestFullName); // Should remain unchanged
    }

    [Test]
    public void UpdateProfile_WithNullValues_ShouldClearFields()
    {
        // Arrange
        var profile = TeacherProfile.Create(Guid.NewGuid(), TestFullName, "Bio", "Specialization");

        // Act
        profile.UpdateProfile(bio: null, specialization: null);

        // Assert
        profile.Bio.Should().BeNull();
        profile.Specialization.Should().BeNull();
    }

    [Test]
    public void UpdateProfile_WithEmptyStrings_ShouldSetEmptyValues()
    {
        // Arrange
        var profile = TeacherProfile.Create(Guid.NewGuid(), TestFullName, "Bio", "Specialization");

        // Act
        profile.UpdateProfile(bio: "", specialization: "");

        // Assert
        profile.Bio.Should().Be("");
        profile.Specialization.Should().Be("");
    }

    [Test]
    public void UpdateProfile_WithPartialUpdate_ShouldUpdateOnlySpecifiedFields()
    {
        // Arrange
        var originalBio = "Original bio";
        var originalSpecialization = "Original specialization";
        var profile = TeacherProfile.Create(Guid.NewGuid(), TestFullName, originalBio, originalSpecialization);
        var newSpecialization = "Updated specialization";

        // Act
        profile.UpdateProfile(specialization: newSpecialization);

        // Assert
        profile.Bio.Should().Be(originalBio); // Should remain unchanged
        profile.Specialization.Should().Be(newSpecialization);
        profile.FullName.Should().Be(TestFullName); // Should remain unchanged
    }

    #endregion

    #region UpdateSpecialization Tests

    [Test]
    public void UpdateSpecialization_WithNewSpecialization_ShouldUpdateSuccessfully()
    {
        // Arrange
        var profile = TeacherProfile.Create(Guid.NewGuid(), TestFullName, "Bio", "Old Specialization");
        var newSpecialization = "New Specialization";
        var originalUpdatedAt = profile.UpdatedAt;

        // Act
        profile.UpdateSpecialization(newSpecialization);

        // Assert
        profile.Specialization.Should().Be(newSpecialization);
        profile.UpdatedAt.Should().BeAfter(originalUpdatedAt);
    }

    [Test]
    public void UpdateSpecialization_WithSameSpecialization_ShouldNotUpdateTimestamp()
    {
        // Arrange
        var specialization = "Same Specialization";
        var profile = TeacherProfile.Create(Guid.NewGuid(), TestFullName, "Bio", specialization);
        var originalUpdatedAt = profile.UpdatedAt;

        // Act
        profile.UpdateSpecialization(specialization);

        // Assert
        profile.UpdatedAt.Should().Be(originalUpdatedAt);
    }

    [Test]
    public void UpdateSpecialization_WithNullValue_ShouldSetNull()
    {
        // Arrange
        var profile = TeacherProfile.Create(Guid.NewGuid(), TestFullName, "Bio", "Specialization");

        // Act
        profile.UpdateSpecialization(null);

        // Assert
        profile.Specialization.Should().BeNull();
    }

    [Test]
    public void UpdateSpecialization_WithEmptyString_ShouldSetEmpty()
    {
        // Arrange
        var profile = TeacherProfile.Create(Guid.NewGuid(), TestFullName, "Bio", "Specialization");

        // Act
        profile.UpdateSpecialization("");

        // Assert
        profile.Specialization.Should().Be("");
    }

    #endregion

    #region Business Logic Tests

    [Test]
    public void HasSpecialization_WithSpecialization_ShouldReturnTrue()
    {
        // Arrange
        var profile = TeacherProfile.Create(Guid.NewGuid(), TestFullName, "Bio", "Computer Science");

        // Act & Assert
        profile.HasSpecialization().Should().BeTrue();
    }

    [Test]
    public void HasSpecialization_WithoutSpecialization_ShouldReturnFalse()
    {
        // Arrange
        var profile = TeacherProfile.Create(Guid.NewGuid(), TestFullName);

        // Act & Assert
        profile.HasSpecialization().Should().BeFalse();
    }

    [Test]
    public void HasSpecialization_WithEmptySpecialization_ShouldReturnFalse()
    {
        // Arrange
        var profile = TeacherProfile.Create(Guid.NewGuid(), TestFullName, "Bio", "");

        // Act & Assert
        profile.HasSpecialization().Should().BeFalse();
    }

    [Test]
    public void HasSpecialization_WithWhitespaceSpecialization_ShouldReturnFalse()
    {
        // Arrange
        var profile = TeacherProfile.Create(Guid.NewGuid(), TestFullName, "Bio", "   ");

        // Act & Assert
        profile.HasSpecialization().Should().BeFalse();
    }

    [Test]
    public void IsProfileComplete_WithBothBioAndSpecialization_ShouldReturnTrue()
    {
        // Arrange
        var profile = TeacherProfile.Create(Guid.NewGuid(), TestFullName, "Bio", "Specialization");

        // Act & Assert
        profile.IsProfileComplete().Should().BeTrue();
    }

    [Test]
    public void IsProfileComplete_WithoutBio_ShouldReturnFalse()
    {
        // Arrange
        var profile = TeacherProfile.Create(Guid.NewGuid(), TestFullName, null, "Specialization");

        // Act & Assert
        profile.IsProfileComplete().Should().BeFalse();
    }

    [Test]
    public void IsProfileComplete_WithoutSpecialization_ShouldReturnFalse()
    {
        // Arrange
        var profile = TeacherProfile.Create(Guid.NewGuid(), TestFullName, "Bio", null);

        // Act & Assert
        profile.IsProfileComplete().Should().BeFalse();
    }

    [Test]
    public void IsProfileComplete_WithEmptyBio_ShouldReturnFalse()
    {
        // Arrange
        var profile = TeacherProfile.Create(Guid.NewGuid(), TestFullName, "", "Specialization");

        // Act & Assert
        profile.IsProfileComplete().Should().BeFalse();
    }

    [Test]
    public void IsProfileComplete_WithEmptySpecialization_ShouldReturnFalse()
    {
        // Arrange
        var profile = TeacherProfile.Create(Guid.NewGuid(), TestFullName, "Bio", "");

        // Act & Assert
        profile.IsProfileComplete().Should().BeFalse();
    }

    [Test]
    public void IsProfileComplete_WithWhitespaceBio_ShouldReturnFalse()
    {
        // Arrange
        var profile = TeacherProfile.Create(Guid.NewGuid(), TestFullName, "   ", "Specialization");

        // Act & Assert
        profile.IsProfileComplete().Should().BeFalse();
    }

    [Test]
    public void IsProfileComplete_WithWhitespaceSpecialization_ShouldReturnFalse()
    {
        // Arrange
        var profile = TeacherProfile.Create(Guid.NewGuid(), TestFullName, "Bio", "   ");

        // Act & Assert
        profile.IsProfileComplete().Should().BeFalse();
    }

    #endregion

    #region Edge Cases and Domain Invariants

    [Test]
    public void TeacherProfile_ShouldMaintainCreatedAtImmutable()
    {
        // Arrange
        var profile = TeacherProfile.Create(Guid.NewGuid(), TestFullName);
        var originalCreatedAt = profile.CreatedAt;

        // Act - Multiple updates
        profile.UpdateProfile(bio: "New bio");
        profile.UpdateSpecialization("New specialization");

        // Assert
        profile.CreatedAt.Should().Be(originalCreatedAt);
    }

    [Test]
    public void TeacherProfile_UpdatedAt_ShouldChangeOnlyWhenFieldsChange()
    {
        // Arrange
        var profile = TeacherProfile.Create(Guid.NewGuid(), TestFullName, "Bio", "Specialization");
        var originalUpdatedAt = profile.UpdatedAt;

        // Act - Try to update with same values
        profile.UpdateProfile(TestFullName, "Bio", "Specialization");

        // Assert
        profile.UpdatedAt.Should().Be(originalUpdatedAt);
    }

    [Test]
    public void TeacherProfile_WithComplexSpecializations_ShouldHandleCorrectly()
    {
        // Arrange
        var complexSpecialization = "Machine Learning, Artificial Intelligence, Deep Learning, Computer Vision, Natural Language Processing";
        var profile = TeacherProfile.Create(Guid.NewGuid(), TestFullName, "Bio", complexSpecialization);

        // Act & Assert
        profile.Specialization.Should().Be(complexSpecialization);
        profile.HasSpecialization().Should().BeTrue();
        profile.IsProfileComplete().Should().BeTrue();
    }

    [Test]
    public void TeacherProfile_WithLongBio_ShouldHandleCorrectly()
    {
        // Arrange
        var longBio = new string('A', 2000); // Very long bio
        var profile = TeacherProfile.Create(Guid.NewGuid(), TestFullName, longBio, "Specialization");

        // Act & Assert
        profile.Bio.Should().Be(longBio);
        profile.IsProfileComplete().Should().BeTrue();
    }

    [Test]
    public void TeacherProfile_WithSpecialCharacters_ShouldHandleCorrectly()
    {
        // Arrange
        var bioWithSpecialChars = "Experienced in C++, C#, JavaScript & Python. Expert in AI/ML & Data Science!";
        var specializationWithSpecialChars = "AI/ML, IoT & Blockchain Development";
        var profile = TeacherProfile.Create(Guid.NewGuid(), TestFullName, bioWithSpecialChars, specializationWithSpecialChars);

        // Act & Assert
        profile.Bio.Should().Be(bioWithSpecialChars);
        profile.Specialization.Should().Be(specializationWithSpecialChars);
        profile.IsProfileComplete().Should().BeTrue();
    }

    [Test]
    public void TeacherProfile_WithVietnameseContent_ShouldHandleCorrectly()
    {
        // Arrange
        var vietnameseBio = "Giảng viên kinh nghiệm với hơn 15 năm giảng dạy trong lĩnh vực Khoa học máy tính";
        var vietnameseSpecialization = "Trí tuệ nhân tạo và Học máy";
        var profile = TeacherProfile.Create(Guid.NewGuid(), TestFullName, vietnameseBio, vietnameseSpecialization);

        // Act & Assert
        profile.Bio.Should().Be(vietnameseBio);
        profile.Specialization.Should().Be(vietnameseSpecialization);
        profile.IsProfileComplete().Should().BeTrue();
    }

    [Test]
    public void UpdateProfile_WithMultipleConsecutiveUpdates_ShouldMaintainConsistency()
    {
        // Arrange
        var profile = TeacherProfile.Create(Guid.NewGuid(), TestFullName);
        var originalCreatedAt = profile.CreatedAt;

        // Act - Multiple consecutive updates
        profile.UpdateProfile(bio: "First bio");
        var firstUpdateTime = profile.UpdatedAt;

        profile.UpdateSpecialization("First specialization");
        var secondUpdateTime = profile.UpdatedAt;

        profile.UpdateProfile(bio: "Second bio", specialization: "Second specialization");
        var thirdUpdateTime = profile.UpdatedAt;

        // Assert
        profile.CreatedAt.Should().Be(originalCreatedAt);
        firstUpdateTime.Should().BeAfter(originalCreatedAt);
        secondUpdateTime.Should().BeAfter(firstUpdateTime);
        thirdUpdateTime.Should().BeAfter(secondUpdateTime);

        profile.Bio.Should().Be("Second bio");
        profile.Specialization.Should().Be("Second specialization");
    }

    #endregion
}