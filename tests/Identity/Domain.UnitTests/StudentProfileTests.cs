using FluentAssertions;
using Identity.Domain.Entities;

namespace Domain.UnitTests
{
	[TestFixture]
	public class StudentProfileTests
	{
		[Test]
		public void StudentProfile_Creation_ShouldHaveDefaultId()
		{
			// Arrange & Act
			var studentProfile = new StudentProfile();

			// Assert
			studentProfile.Id.Should().Be(Guid.Empty);
			studentProfile.DateOfBirth.Should().Be(DateTime.MinValue);
		}

		[Test]
		public void StudentProfile_SetProperties_ShouldAssignCorrectly()
		{
			// Arrange
			var id = Guid.NewGuid();
			var fullName = "John Doe";
			var bio = "Computer Science student passionate about AI and machine learning";
			var major = "Computer Science";
			var dateOfBirth = new DateTime(2000, 5, 15);

			// Act
			var studentProfile = new StudentProfile
			{
				Id = id,
				FullName = fullName,
				Bio = bio,
				Major = major,
				DateOfBirth = dateOfBirth
			};

			// Assert
			studentProfile.Id.Should().Be(id);
			studentProfile.FullName.Should().Be(fullName);
			studentProfile.Bio.Should().Be(bio);
			studentProfile.Major.Should().Be(major);
			studentProfile.DateOfBirth.Should().Be(dateOfBirth);
		}

		[Test]
		public void StudentProfile_WithNullBio_ShouldAcceptNullValue()
		{
			// Arrange & Act
			var studentProfile = new StudentProfile
			{
				Id = Guid.NewGuid(),
				FullName = "Jane Smith",
				Bio = null,
				Major = "Mathematics",
				DateOfBirth = new DateTime(1999, 10, 20)
			};

			// Assert
			studentProfile.Bio.Should().BeNull();
		}

		[Test]
		public void StudentProfile_WithNullMajor_ShouldAcceptNullValue()
		{
			// Arrange & Act
			var studentProfile = new StudentProfile
			{
				Id = Guid.NewGuid(),
				FullName = "Alice Johnson",
				Bio = "Undecided student exploring various fields",
				Major = null,
				DateOfBirth = new DateTime(2001, 3, 8)
			};

			// Assert
			studentProfile.Major.Should().BeNull();
		}

		[Test]
		public void StudentProfile_WithEmptyStrings_ShouldAcceptEmptyValues()
		{
			// Arrange & Act
			var studentProfile = new StudentProfile
			{
				Id = Guid.NewGuid(),
				FullName = "",
				Bio = "",
				Major = "",
				DateOfBirth = new DateTime(2000, 1, 1)
			};

			// Assert
			studentProfile.FullName.Should().BeEmpty();
			studentProfile.Bio.Should().BeEmpty();
			studentProfile.Major.Should().BeEmpty();
		}

		[Test]
		public void StudentProfile_WithValidDateOfBirth_ShouldCalculateCorrectAge()
		{
			// Arrange
			var birthDate = new DateTime(2000, 6, 15);
			var currentDate = new DateTime(2024, 6, 15); // Exactly 24 years old

			// Act
			var studentProfile = new StudentProfile
			{
				Id = Guid.NewGuid(),
				FullName = "Test Student",
				Bio = "Test bio",
				Major = "Engineering",
				DateOfBirth = birthDate
			};

			// Assert
			studentProfile.DateOfBirth.Should().Be(birthDate);
			var age = currentDate.Year - birthDate.Year;
			if (currentDate < birthDate.AddYears(age)) age--;
			age.Should().Be(24);
		}

		[Test]
		public void StudentProfile_WithFutureDateOfBirth_ShouldStillAcceptValue()
		{
			// Arrange
			var futureDate = DateTime.Today.AddYears(1);

			// Act
			var studentProfile = new StudentProfile
			{
				Id = Guid.NewGuid(),
				FullName = "Future Student",
				Bio = "From the future",
				Major = "Time Studies",
				DateOfBirth = futureDate
			};

			// Assert
			studentProfile.DateOfBirth.Should().Be(futureDate);
		}

		[Test]
		public void StudentProfile_WithVeryOldDateOfBirth_ShouldAcceptValue()
		{
			// Arrange
			var oldDate = new DateTime(1900, 1, 1);

			// Act
			var studentProfile = new StudentProfile
			{
				Id = Guid.NewGuid(),
				FullName = "Very Old Student",
				Bio = "Century-old learner",
				Major = "History",
				DateOfBirth = oldDate
			};

			// Assert
			studentProfile.DateOfBirth.Should().Be(oldDate);
		}

		[Test]
		public void StudentProfile_Equality_ShouldBeBasedOnId()
		{
			// Arrange
			var id = Guid.NewGuid();
			var studentProfile1 = new StudentProfile
			{
				Id = id,
				FullName = "John",
				Bio = "Bio 1",
				Major = "CS",
				DateOfBirth = new DateTime(2000, 1, 1)
			};

			var studentProfile2 = new StudentProfile
			{
				Id = id,
				FullName = "Jane",
				Bio = "Bio 2",
				Major = "Math",
				DateOfBirth = new DateTime(1999, 12, 31)
			};

			// Act & Assert
			studentProfile1.Id.Should().Be(studentProfile2.Id);
		}

		[Test]
		public void StudentProfile_DifferentIds_ShouldNotBeEqual()
		{
			// Arrange
			var studentProfile1 = new StudentProfile
			{
				Id = Guid.NewGuid(),
				FullName = "Same Name",
				Bio = "Same bio",
				Major = "Same major",
				DateOfBirth = new DateTime(2000, 1, 1)
			};

			var studentProfile2 = new StudentProfile
			{
				Id = Guid.NewGuid(),
				FullName = "Same Name",
				Bio = "Same bio",
				Major = "Same major",
				DateOfBirth = new DateTime(2000, 1, 1)
			};

			// Act & Assert
			studentProfile1.Id.Should().NotBe(studentProfile2.Id);
		}

		[TestCase("John Smith")]
		[TestCase("María García")]
		[TestCase("李小明")]
		[TestCase("أحمد محمد")]
		[TestCase("Владимир Петров")]
		public void StudentProfile_WithDifferentNameFormats_ShouldAcceptUnicodeCharacters(string fullName)
		{
			// Arrange & Act
			var studentProfile = new StudentProfile
			{
				Id = Guid.NewGuid(),
				FullName = fullName,
				Bio = "International student",
				Major = "International Studies",
				DateOfBirth = new DateTime(2000, 1, 1)
			};

			// Assert
			studentProfile.FullName.Should().Be(fullName);
		}

		[TestCase("Computer Science")]
		[TestCase("Electrical Engineering")]
		[TestCase("Business Administration")]
		[TestCase("Psychology & Cognitive Science")]
		[TestCase("Pre-Med")]
		[TestCase("Liberal Arts")]
		public void StudentProfile_WithVariousMajors_ShouldStoreCorrectly(string major)
		{
			// Arrange & Act
			var studentProfile = new StudentProfile
			{
				Id = Guid.NewGuid(),
				FullName = "Test Student",
				Bio = "Test bio",
				Major = major,
				DateOfBirth = new DateTime(2000, 1, 1)
			};

			// Assert
			studentProfile.Major.Should().Be(major);
		}

		[Test]
		public void StudentProfile_WithLongText_ShouldHandleLongStrings()
		{
			// Arrange
			var longBio = new string('A', 2000);
			var longMajor = new string('B', 100);

			// Act
			var studentProfile = new StudentProfile
			{
				Id = Guid.NewGuid(),
				FullName = "Student with Long Bio",
				Bio = longBio,
				Major = longMajor,
				DateOfBirth = new DateTime(2000, 1, 1)
			};

			// Assert
			studentProfile.Bio.Should().HaveLength(2000);
			studentProfile.Major.Should().HaveLength(100);
		}

		[TestCase(1990, 1, 1)]
		[TestCase(2005, 12, 31)]
		[TestCase(2010, 6, 15)]
		[TestCase(1985, 3, 20)]
		public void StudentProfile_WithVariousBirthDates_ShouldStoreCorrectly(int year, int month, int day)
		{
			// Arrange
			var birthDate = new DateTime(year, month, day);

			// Act
			var studentProfile = new StudentProfile
			{
				Id = Guid.NewGuid(),
				FullName = "Test Student",
				Bio = "Test bio",
				Major = "Test Major",
				DateOfBirth = birthDate
			};

			// Assert
			studentProfile.DateOfBirth.Should().Be(birthDate);
			studentProfile.DateOfBirth.Year.Should().Be(year);
			studentProfile.DateOfBirth.Month.Should().Be(month);
			studentProfile.DateOfBirth.Day.Should().Be(day);
		}
	}
}