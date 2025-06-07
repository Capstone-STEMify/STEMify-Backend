using NUnit.Framework;
using FluentAssertions;
using Identity.Domain.ValueObjects;

namespace Domain.UnitTests.ValueObjects;

[TestFixture]
public class FullNameTests
{
    [Test]
    public void Create_WithValidFullName_ShouldCreateSuccessfully()
    {
        // Arrange
        var validFullName = "Nguyễn Văn An";

        // Act
        var fullName = FullName.Create(validFullName);

        // Assert
        fullName.Should().NotBeNull();
        fullName.Value.Should().Be(validFullName);
    }

    [TestCase("John Doe")]
    [TestCase("Mary Jane")]
    [TestCase("Nguyễn Văn An")]
    [TestCase("O'Connor")]
    [TestCase("Jean-Pierre")]
    [TestCase("Mary-Jane O'Connor")]
    [TestCase("José María")]
    public void Create_WithValidFullNames_ShouldCreateSuccessfully(string validFullName)
    {
        // Act
        var fullName = FullName.Create(validFullName);

        // Assert
        fullName.Should().NotBeNull();
        fullName.Value.Should().Be(validFullName);
    }

    [Test]
    public void Create_WithValidFullName_ShouldTrimWhitespace()
    {
        // Arrange
        var inputFullName = "  Nguyễn Văn An  ";
        var expectedFullName = "Nguyễn Văn An";

        // Act
        var fullName = FullName.Create(inputFullName);

        // Assert
        fullName.Value.Should().Be(expectedFullName);
    }

    [Test]
    public void Create_WithMultipleSpaces_ShouldNormalizeSpaces()
    {
        // Arrange
        var inputFullName = "Nguyễn    Văn     An";
        var expectedFullName = "Nguyễn Văn An";

        // Act
        var fullName = FullName.Create(inputFullName);

        // Assert
        fullName.Value.Should().Be(expectedFullName);
    }

    [TestCase("")]
    [TestCase("   ")]
    public void Create_WithNullOrWhitespace_ShouldThrowArgumentException(string invalidFullName)
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => FullName.Create(invalidFullName));
        exception.Message.Should().Contain("Full name cannot be empty");
    }

    [Test]
    public void Create_WithNull_ShouldThrowArgumentException()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => FullName.Create(null!));
        exception.Message.Should().Contain("Full name cannot be empty");
    }

    [TestCase("A")]
    [TestCase("N")]
    public void Create_WithTooShortName_ShouldThrowArgumentException(string shortName)
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => FullName.Create(shortName));
        exception.Message.Should().Contain("Full name must be at least 2 characters");
    }

    [Test]
    public void Create_WithTooLongName_ShouldThrowArgumentException()
    {
        // Arrange
        var longName = new string('a', 101); // 101 characters

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => FullName.Create(longName));
        exception.Message.Should().Contain("Full name cannot be more than 100 characters");
    }

    [TestCase("Nguyễn Văn An123")]
    [TestCase("Nguyễn@Văn")]
    [TestCase("Nguyễn#Văn")]
    [TestCase("Nguyễn$Văn")]
    [TestCase("Nguyễn%Văn")]
    public void Create_WithInvalidCharacters_ShouldThrowArgumentException(string invalidName)
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => FullName.Create(invalidName));
        exception.Message.Should().Contain("Full name can only contain letters, spaces, quotes and hyphens");
    }

    [Test]
    public void ImplicitConversion_ToString_ShouldReturnValue()
    {
        // Arrange
        var fullNameValue = "Nguyễn Văn An";
        var fullName = FullName.Create(fullNameValue);

        // Act
        string convertedFullName = fullName;

        // Assert
        convertedFullName.Should().Be(fullNameValue);
    }

    [Test]
    public void ToString_ShouldReturnValue()
    {
        // Arrange
        var fullNameValue = "Nguyễn Văn An";
        var fullName = FullName.Create(fullNameValue);

        // Act
        var result = fullName.ToString();

        // Assert
        result.Should().Be(fullNameValue);
    }

    [Test]
    public void Equals_WithSameValue_ShouldReturnTrue()
    {
        // Arrange
        var fullNameValue = "Nguyễn Văn An";
        var fullName1 = FullName.Create(fullNameValue);
        var fullName2 = FullName.Create(fullNameValue);

        // Act & Assert
        fullName1.Should().Be(fullName2);
        fullName1.GetHashCode().Should().Be(fullName2.GetHashCode());
    }

    [Test]
    public void Equals_WithDifferentValue_ShouldReturnFalse()
    {
        // Arrange
        var fullName1 = FullName.Create("Nguyễn Văn An");
        var fullName2 = FullName.Create("Trần Thị Bình");

        // Act & Assert
        fullName1.Should().NotBe(fullName2);
    }

    [Test]
    public void Create_WithMaxValidLength_ShouldCreateSuccessfully()
    {
        // Arrange
        var maxLengthName = new string('a', 100); // Exactly 100 characters

        // Act
        var fullName = FullName.Create(maxLengthName);

        // Assert
        fullName.Should().NotBeNull();
        fullName.Value.Should().Be(maxLengthName);
    }

    [Test]
    public void Create_WithMinValidLength_ShouldCreateSuccessfully()
    {
        // Arrange
        var minLengthName = "An"; // Exactly 2 characters

        // Act
        var fullName = FullName.Create(minLengthName);

        // Assert
        fullName.Should().NotBeNull();
        fullName.Value.Should().Be(minLengthName);
    }

    [Test]
    public void Create_FullNameRecord_ShouldSupportRecordFeatures()
    {
        // Arrange
        var fullNameValue = "Nguyễn Văn An";
        var fullName = FullName.Create(fullNameValue);

        // Act & Assert - Record should support with expressions
        var newFullName = fullName with { };
        newFullName.Should().Be(fullName);
        newFullName.Value.Should().Be(fullName.Value);
    }

    [TestCase("Mc'Donald")]
    [TestCase("O'Brien")]
    [TestCase("D'Angelo")]
    public void Create_WithApostrophes_ShouldCreateSuccessfully(string validName)
    {
        // Act
        var fullName = FullName.Create(validName);

        // Assert
        fullName.Should().NotBeNull();
        fullName.Value.Should().Be(validName);
    }

    [TestCase("Anne-Marie")]
    [TestCase("Jean-Claude")]
    [TestCase("Mary-Jane")]
    public void Create_WithHyphens_ShouldCreateSuccessfully(string validName)
    {
        // Act
        var fullName = FullName.Create(validName);

        // Assert
        fullName.Should().NotBeNull();
        fullName.Value.Should().Be(validName);
    }

    [Test]
    public void Create_WithUnicodeCharacters_ShouldCreateSuccessfully()
    {
        // Arrange
        var unicodeName = "José María González";

        // Act
        var fullName = FullName.Create(unicodeName);

        // Assert
        fullName.Should().NotBeNull();
        fullName.Value.Should().Be(unicodeName);
    }

    [Test]
    public void ValueProperty_ShouldBeReadOnly()
    {
        // Arrange
        var fullNameValue = "Nguyễn Văn An";
        var fullName = FullName.Create(fullNameValue);

        // Act & Assert
        fullName.Value.Should().Be(fullNameValue);
        // Value property should be get-only, so this test just verifies it's accessible
    }

    [TestCase("Name123")]
    [TestCase("Name@Domain")]
    [TestCase("Name#Symbol")]
    [TestCase("Name$Money")]
    [TestCase("Name%Percent")]
    [TestCase("Name&And")]
    [TestCase("Name*Star")]
    [TestCase("Name+Plus")]
    [TestCase("Name=Equal")]
    [TestCase("Name(Paren")]
    [TestCase("Name)Paren")]
    [TestCase("Name[Bracket")]
    [TestCase("Name]Bracket")]
    [TestCase("Name{Brace")]
    [TestCase("Name}Brace")]
    [TestCase("Name|Pipe")]
    [TestCase("Name\\Backslash")]
    [TestCase("Name/Slash")]
    [TestCase("Name:Colon")]
    [TestCase("Name;Semicolon")]
    [TestCase("Name\"Quote")]
    [TestCase("Name<Less")]
    [TestCase("Name>Greater")]
    [TestCase("Name,Comma")]
    [TestCase("Name.Period")]
    [TestCase("Name?Question")]
    [TestCase("Name!Exclamation")]
    [TestCase("Name~Tilde")]
    [TestCase("Name`Backtick")]
    public void Create_WithNumbersAndSpecialCharacters_ShouldThrowArgumentException(string invalidName)
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => FullName.Create(invalidName));
        exception.Message.Should().Contain("Full name can only contain letters, spaces, quotes and hyphens");
    }

    [Test]
    public void Create_WithLeadingAndTrailingSpaces_ShouldTrimCorrectly()
    {
        // Arrange
        var nameWithSpaces = "   Nguyễn Văn An   ";
        var expectedName = "Nguyễn Văn An";

        // Act
        var fullName = FullName.Create(nameWithSpaces);

        // Assert
        fullName.Value.Should().Be(expectedName);
    }

    [Test]
    public void Create_WithTabsAndNewlines_ShouldNormalizeToSpaces()
    {
        // Arrange
        var nameWithWhitespace = "Nguyễn\t\t\tVăn\n\n\nAn";
        var expectedName = "Nguyễn Văn An";

        // Act
        var fullName = FullName.Create(nameWithWhitespace);

        // Assert
        fullName.Value.Should().Be(expectedName);
    }
}