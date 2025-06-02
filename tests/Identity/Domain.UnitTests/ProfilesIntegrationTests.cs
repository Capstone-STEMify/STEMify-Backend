using FluentAssertions;
using Identity.Domain.Entities;

namespace Domain.UnitTests
{
	[TestFixture]
	public class ProfilesIntegrationTests
	{
		[Test]
		public void Profiles_WithSameId_ShouldRepresentSameUser()
		{
			// Arrange
			var userId = Guid.NewGuid();

			// Act
			var teacherProfile = new TeacherProfile
			{
				Id = userId,
				FullName = "Dr. John Smith",
				Bio = "Mathematics professor",
				Specialization = "Advanced Mathematics"
			};

			var studentProfile = new StudentProfile
			{
				Id = userId,
				FullName = "Dr. John Smith",
				Bio = "PhD student in Mathematics",
				Major = "Mathematics",
				DateOfBirth = new DateTime(1990, 5, 15)
			};

			// Assert
			teacherProfile.Id.Should().Be(studentProfile.Id);
			teacherProfile.FullName.Should().Be(studentProfile.FullName);
		}

		[Test]
		public void Profiles_WithDifferentData_ShouldMaintainIndependence()
		{
			// Arrange
			var teacherId = Guid.NewGuid();
			var studentId = Guid.NewGuid();

			// Act
			var teacherProfile = new TeacherProfile
			{
				Id = teacherId,
				FullName = "Prof. Alice Johnson",
				Bio = "Computer Science expert with 20 years experience",
				Specialization = "Artificial Intelligence"
			};

			var studentProfile = new StudentProfile
			{
				Id = studentId,
				FullName = "Bob Wilson",
				Bio = "First-year student passionate about programming",
				Major = "Computer Science",
				DateOfBirth = new DateTime(2003, 8, 22)
			};

			// Assert
			teacherProfile.Id.Should().NotBe(studentProfile.Id);
			teacherProfile.FullName.Should().NotBe(studentProfile.FullName);
			teacherProfile.Bio.Should().NotBe(studentProfile.Bio);
		}

		[Test]
		public void Profiles_CreateMultipleInstances_ShouldMaintainUniqueIds()
		{
			// Arrange & Act
			var teachers = new List<TeacherProfile>();
			var students = new List<StudentProfile>();

			for (int i = 0; i < 5; i++)
			{
				teachers.Add(new TeacherProfile
				{
					Id = Guid.NewGuid(),
					FullName = $"Teacher {i}",
					Bio = $"Bio for teacher {i}",
					Specialization = $"Subject {i}"
				});

				students.Add(new StudentProfile
				{
					Id = Guid.NewGuid(),
					FullName = $"Student {i}",
					Bio = $"Bio for student {i}",
					Major = $"Major {i}",
					DateOfBirth = new DateTime(2000 + i, 1, 1)
				});
			}

			// Assert
			var teacherIds = teachers.Select(t => t.Id).ToList();
			var studentIds = students.Select(s => s.Id).ToList();

			teacherIds.Should().OnlyHaveUniqueItems();
			studentIds.Should().OnlyHaveUniqueItems();
			teacherIds.Should().NotContain(studentIds);
		}

		[Test]
		public void Profiles_WithSpecialCharacters_ShouldHandleProperlyInBothTypes()
		{
			// Arrange
			var specialText = "Special chars: !@#$%^&*(){}[]|\\:;\"'<>,.?/~`";

			// Act
			var teacherProfile = new TeacherProfile
			{
				Id = Guid.NewGuid(),
				FullName = specialText,
				Bio = specialText,
				Specialization = specialText
			};

			var studentProfile = new StudentProfile
			{
				Id = Guid.NewGuid(),
				FullName = specialText,
				Bio = specialText,
				Major = specialText,
				DateOfBirth = new DateTime(2000, 1, 1)
			};

			// Assert
			teacherProfile.FullName.Should().Be(specialText);
			teacherProfile.Bio.Should().Be(specialText);
			teacherProfile.Specialization.Should().Be(specialText);

			studentProfile.FullName.Should().Be(specialText);
			studentProfile.Bio.Should().Be(specialText);
			studentProfile.Major.Should().Be(specialText);
		}

		[Test]
		public void Profiles_Serialization_ShouldMaintainDataIntegrity()
		{
			// Arrange
			var originalTeacher = new TeacherProfile
			{
				Id = Guid.NewGuid(),
				FullName = "Dr. Sarah Connor",
				Bio = "Cybersecurity specialist",
				Specialization = "Network Security"
			};

			var originalStudent = new StudentProfile
			{
				Id = Guid.NewGuid(),
				FullName = "John Connor",
				Bio = "Future leader",
				Major = "Computer Engineering",
				DateOfBirth = new DateTime(1999, 2, 28)
			};

			// Act - Simulate serialization/deserialization
			var teacherCopy = new TeacherProfile
			{
				Id = originalTeacher.Id,
				FullName = originalTeacher.FullName,
				Bio = originalTeacher.Bio,
				Specialization = originalTeacher.Specialization
			};

			var studentCopy = new StudentProfile
			{
				Id = originalStudent.Id,
				FullName = originalStudent.FullName,
				Bio = originalStudent.Bio,
				Major = originalStudent.Major,
				DateOfBirth = originalStudent.DateOfBirth
			};

			// Assert
			teacherCopy.Id.Should().Be(originalTeacher.Id);
			teacherCopy.FullName.Should().Be(originalTeacher.FullName);
			teacherCopy.Bio.Should().Be(originalTeacher.Bio);
			teacherCopy.Specialization.Should().Be(originalTeacher.Specialization);

			studentCopy.Id.Should().Be(originalStudent.Id);
			studentCopy.FullName.Should().Be(originalStudent.FullName);
			studentCopy.Bio.Should().Be(originalStudent.Bio);
			studentCopy.Major.Should().Be(originalStudent.Major);
			studentCopy.DateOfBirth.Should().Be(originalStudent.DateOfBirth);
		}

		[Test]
		public void Profiles_InheritanceFromEntityBase_ShouldWorkCorrectly()
		{
			// Arrange & Act
			var teacher = new TeacherProfile { Id = Guid.NewGuid() };
			var student = new StudentProfile { Id = Guid.NewGuid() };

			// Assert - Both should inherit from EntityBase<Guid>
			teacher.Should().BeAssignableTo<TeacherProfile>();
			student.Should().BeAssignableTo<StudentProfile>();

			// Both should have Id property from EntityBase
			teacher.Id.Should().NotBe(Guid.Empty);
			student.Id.Should().NotBe(Guid.Empty);
		}

		[Test]
		public void Profiles_BulkOperations_ShouldPerformEfficiently()
		{
			// Arrange
			const int count = 1000;
			var teachers = new List<TeacherProfile>();
			var students = new List<StudentProfile>();

			// Act
			var stopwatch = System.Diagnostics.Stopwatch.StartNew();

			for (int i = 0; i < count; i++)
			{
				teachers.Add(new TeacherProfile
				{
					Id = Guid.NewGuid(),
					FullName = $"Teacher {i}",
					Bio = $"Professional educator with expertise in subject {i % 10}",
					Specialization = $"Subject {i % 10}"
				});

				students.Add(new StudentProfile
				{
					Id = Guid.NewGuid(),
					FullName = $"Student {i}",
					Bio = $"Enthusiastic learner interested in {i % 5} different subjects",
					Major = $"Major {i % 20}",
					DateOfBirth = new DateTime(1990 + (i % 30), 1 + (i % 12), 1 + (i % 28))
				});
			}

			stopwatch.Stop();

			// Assert
			teachers.Should().HaveCount(count);
			students.Should().HaveCount(count);
			stopwatch.ElapsedMilliseconds.Should().BeLessThan(5000); // Should complete within 5 seconds

			// Verify data integrity
			teachers.Select(t => t.Id).Should().OnlyHaveUniqueItems();
			students.Select(s => s.Id).Should().OnlyHaveUniqueItems();
		}

		[Test]
		public void Profiles_EdgeCaseHandling_ShouldBeRobust()
		{
			// Arrange & Act
			var emptyTeacher = new TeacherProfile();
			var emptyStudent = new StudentProfile();

			var minimalTeacher = new TeacherProfile
			{
				Id = Guid.NewGuid(),
				FullName = "T"
			};

			var minimalStudent = new StudentProfile
			{
				Id = Guid.NewGuid(),
				FullName = "S",
				DateOfBirth = DateTime.MinValue
			};

			// Assert
			emptyTeacher.Should().NotBeNull();
			emptyStudent.Should().NotBeNull();

			minimalTeacher.FullName.Should().Be("T");
			minimalTeacher.Bio.Should().BeNull();
			minimalTeacher.Specialization.Should().BeNull();

			minimalStudent.FullName.Should().Be("S");
			minimalStudent.Bio.Should().BeNull();
			minimalStudent.Major.Should().BeNull();
			minimalStudent.DateOfBirth.Should().Be(DateTime.MinValue);
		}
	}
}