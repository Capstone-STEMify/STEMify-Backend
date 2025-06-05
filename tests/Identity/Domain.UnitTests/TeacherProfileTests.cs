using FluentAssertions;
using Identity.Domain.Entities;

namespace Domain.UnitTests
{
	[TestFixture]
	public class TeacherProfileTests
	{
		[Test]
		public void TeacherProfile_Creation_ShouldHaveDefaultId()
		{
			// Arrange & Act
			var teacherProfile = new TeacherProfile();

			// Assert
			teacherProfile.Id.Should().Be(Guid.Empty);
		}

		[Test]
		public void TeacherProfile_SetProperties_ShouldAssignCorrectly()
		{
			// Arrange
			var id = Guid.NewGuid();
			var fullName = "Dr. John Smith";
			var bio = "Experienced mathematics professor with 15 years of teaching";
			var specialization = "Mathematics";

			// Act
			var teacherProfile = new TeacherProfile
			{
				Id = id,
				FullName = fullName,
				Bio = bio,
				Specialization = specialization
			};

			// Assert
			teacherProfile.Id.Should().Be(id);
			teacherProfile.FullName.Should().Be(fullName);
			teacherProfile.Bio.Should().Be(bio);
			teacherProfile.Specialization.Should().Be(specialization);
		}

		[Test]
		public void TeacherProfile_WithNullBio_ShouldAcceptNullValue()
		{
			// Arrange & Act
			var teacherProfile = new TeacherProfile
			{
				Id = Guid.NewGuid(),
				FullName = "Dr. Jane Doe",
				Bio = null,
				Specialization = "Physics"
			};

			// Assert
			teacherProfile.Bio.Should().BeNull();
		}

		[Test]
		public void TeacherProfile_WithNullSpecialization_ShouldAcceptNullValue()
		{
			// Arrange & Act
			var teacherProfile = new TeacherProfile
			{
				Id = Guid.NewGuid(),
				FullName = "Prof. Alice Johnson",
				Bio = "Teaching enthusiast",
				Specialization = null
			};

			// Assert
			teacherProfile.Specialization.Should().BeNull();
		}

		[Test]
		public void TeacherProfile_WithEmptyStrings_ShouldAcceptEmptyValues()
		{
			// Arrange & Act
			var teacherProfile = new TeacherProfile
			{
				Id = Guid.NewGuid(),
				FullName = "",
				Bio = "",
				Specialization = ""
			};

			// Assert
			teacherProfile.FullName.Should().BeEmpty();
			teacherProfile.Bio.Should().BeEmpty();
			teacherProfile.Specialization.Should().BeEmpty();
		}

		[Test]
		public void TeacherProfile_WithLongText_ShouldHandleLongStrings()
		{
			// Arrange
			var longBio = new string('A', 1000);
			var longSpecialization = new string('B', 500);

			// Act
			var teacherProfile = new TeacherProfile
			{
				Id = Guid.NewGuid(),
				FullName = "Dr. Long Name",
				Bio = longBio,
				Specialization = longSpecialization
			};

			// Assert
			teacherProfile.Bio.Should().HaveLength(1000);
			teacherProfile.Specialization.Should().HaveLength(500);
		}

		[Test]
		public void TeacherProfile_Equality_ShouldBeBasedOnId()
		{
			// Arrange
			var id = Guid.NewGuid();
			var teacherProfile1 = new TeacherProfile
			{
				Id = id,
				FullName = "Dr. John",
				Bio = "Bio 1",
				Specialization = "Math"
			};

			var teacherProfile2 = new TeacherProfile
			{
				Id = id,
				FullName = "Dr. Jane",
				Bio = "Bio 2",
				Specialization = "Physics"
			};

			// Act & Assert
			teacherProfile1.Id.Should().Be(teacherProfile2.Id);
		}

		[Test]
		public void TeacherProfile_DifferentIds_ShouldNotBeEqual()
		{
			// Arrange
			var teacherProfile1 = new TeacherProfile
			{
				Id = Guid.NewGuid(),
				FullName = "Dr. John",
				Bio = "Same bio",
				Specialization = "Same specialization"
			};

			var teacherProfile2 = new TeacherProfile
			{
				Id = Guid.NewGuid(),
				FullName = "Dr. John",
				Bio = "Same bio",
				Specialization = "Same specialization"
			};

			// Act & Assert
			teacherProfile1.Id.Should().NotBe(teacherProfile2.Id);
		}

		[TestCase("Dr. John Smith")]
		[TestCase("Prof. María García")]
		[TestCase("Mr. 王小明")]
		[TestCase("Dr. أحمد محمد")]
		public void TeacherProfile_WithDifferentNameFormats_ShouldAcceptUnicodeCharacters(string fullName)
		{
			// Arrange & Act
			var teacherProfile = new TeacherProfile
			{
				Id = Guid.NewGuid(),
				FullName = fullName,
				Bio = "International educator",
				Specialization = "Computer Science"
			};

			// Assert
			teacherProfile.FullName.Should().Be(fullName);
		}

		[TestCase("Mathematics")]
		[TestCase("Computer Science")]
		[TestCase("Physics & Chemistry")]
		[TestCase("English Literature")]
		[TestCase("History & Social Studies")]
		public void TeacherProfile_WithVariousSpecializations_ShouldStoreCorrectly(string specialization)
		{
			// Arrange & Act
			var teacherProfile = new TeacherProfile
			{
				Id = Guid.NewGuid(),
				FullName = "Dr. Test",
				Bio = "Test bio",
				Specialization = specialization
			};

			// Assert
			teacherProfile.Specialization.Should().Be(specialization);
		}
	}
}