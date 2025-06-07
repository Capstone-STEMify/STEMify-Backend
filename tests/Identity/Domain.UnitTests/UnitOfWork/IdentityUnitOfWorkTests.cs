using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Interfaces.Repositories;
using Identity.Infrastructor.Persistence;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace Domain.UnitTests.UnitOfWork;

/// <summary>
/// Unit tests for IdentityUnitOfWork with dependency injection
/// </summary>
public class IdentityUnitOfWorkTests
{
	[Fact]
	public void Constructor_WithValidDependencies_ShouldInitializeRepositories()
	{
		// Arrange
		var mockContext = CreateMockDbContext();
		var mockUserRepository = new Mock<IUserRepository>();
		var mockStudentRepository = new Mock<IStudentProfileRepository>();
		var mockTeacherRepository = new Mock<ITeacherProfileRepository>();

		// Act
		var unitOfWork = new IdentityUnitOfWork(
			mockContext,
			mockUserRepository.Object,
			mockStudentRepository.Object,
			mockTeacherRepository.Object);

		// Assert
		Assert.NotNull(unitOfWork.Users);
		Assert.NotNull(unitOfWork.StudentProfiles);
		Assert.NotNull(unitOfWork.TeacherProfiles);

		Assert.Same(mockUserRepository.Object, unitOfWork.Users);
		Assert.Same(mockStudentRepository.Object, unitOfWork.StudentProfiles);
		Assert.Same(mockTeacherRepository.Object, unitOfWork.TeacherProfiles);
	}

	[Fact]
	public void Repositories_ShouldBeInjectedInstances_NotNewInstances()
	{
		// Arrange
		var mockContext = CreateMockDbContext();
		var mockUserRepository = new Mock<IUserRepository>();
		var mockStudentRepository = new Mock<IStudentProfileRepository>();
		var mockTeacherRepository = new Mock<ITeacherProfileRepository>();

		var unitOfWork = new IdentityUnitOfWork(
			mockContext,
			mockUserRepository.Object,
			mockStudentRepository.Object,
			mockTeacherRepository.Object);

		// Act & Assert - Multiple calls should return same instance
		Assert.Same(unitOfWork.Users, unitOfWork.Users);
		Assert.Same(unitOfWork.StudentProfiles, unitOfWork.StudentProfiles);
		Assert.Same(unitOfWork.TeacherProfiles, unitOfWork.TeacherProfiles);
	}

	[Fact]
	public void UnitOfWork_WithMockedRepositories_ShouldEnableTestingBusinessLogic()
	{
		// Arrange
		var mockContext = CreateMockDbContext();
		var mockUserRepository = new Mock<IUserRepository>();
		var mockStudentRepository = new Mock<IStudentProfileRepository>();
		var mockTeacherRepository = new Mock<ITeacherProfileRepository>();

		// Setup mock behavior
		mockUserRepository.Setup(x => x.GetByIdAsync(It.IsAny<Guid>()))
			.ReturnsAsync((Identity.Domain.Entities.User?)null);

		var unitOfWork = new IdentityUnitOfWork(
			mockContext,
			mockUserRepository.Object,
			mockStudentRepository.Object,
			mockTeacherRepository.Object);

		// Act
		var userRepository = unitOfWork.Users;

		// Assert
		Assert.NotNull(userRepository);
		// Can verify mock interactions
		mockUserRepository.Verify(x => x.GetByIdAsync(It.IsAny<Guid>()), Times.Never);
	}

	/// <summary>
	/// Creates a mock ApplicationDbContext for testing
	/// </summary>
	/// <returns>Mocked ApplicationDbContext</returns>
	private static ApplicationDbContext CreateMockDbContext()
	{
		var options = new DbContextOptionsBuilder<ApplicationDbContext>()
			.UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
			.Options;

		return new ApplicationDbContext(options);
	}
}

/// <summary>
/// Example of how the old manual instantiation approach was difficult to test
/// </summary>
public class LegacyUnitOfWorkExample
{
	// ❌ OLD APPROACH - Hard to test due to manual instantiation
	/*
	public class OldIdentityUnitOfWork : UnitOfWork<ApplicationDbContext>
	{
		public IUserRepository Users => _users ??= new UserRepository(Context, this);
		
		// Problem: Cannot mock UserRepository in unit tests
		// Problem: Tight coupling to concrete implementation
		// Problem: Violates Dependency Inversion Principle
	}
	*/

	// ✅ NEW APPROACH - Easy to test with dependency injection
	// See IdentityUnitOfWorkTests above for examples
}