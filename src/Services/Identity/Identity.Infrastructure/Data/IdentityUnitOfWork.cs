using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Interfaces.Repositories;
using Infrastructure.Common;
using Contracts.Common.Interfaces;

namespace Identity.Infrastructure.Data;

/// <summary>
/// Identity Unit of Work implementation with dependency injection for repositories
/// </summary>
public class IdentityUnitOfWork : UnitOfWork<ApplicationDbContext>, IIdentityUnitOfWork
{
	/// <summary>
	/// User repository - injected via DI
	/// </summary>
	public IUserRepository Users { get; }

	/// <summary>
	/// Student profile repository - injected via DI
	/// </summary>
	public IStudentProfileRepository StudentProfiles { get; }

	/// <summary>
	/// Teacher profile repository - injected via DI
	/// </summary>
	public ITeacherProfileRepository TeacherProfiles { get; }

	/// <summary>
	/// Constructor with dependency injection for all repositories
	/// </summary>
	/// <param name="context">Database context</param>
	/// <param name="userRepository">User repository</param>
	/// <param name="studentProfileRepository">Student profile repository</param>
	/// <param name="teacherProfileRepository">Teacher profile repository</param>
	public IdentityUnitOfWork(
		ApplicationDbContext context,
		IUserRepository userRepository,
		IStudentProfileRepository studentProfileRepository,
		ITeacherProfileRepository teacherProfileRepository) : base(context)
	{
		Users = userRepository;
		StudentProfiles = studentProfileRepository;
		TeacherProfiles = teacherProfileRepository;
	}
}