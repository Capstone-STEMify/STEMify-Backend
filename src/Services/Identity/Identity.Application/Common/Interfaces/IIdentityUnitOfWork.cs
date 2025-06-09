using Identity.Application.Common.Interfaces.Repositories;
using Contracts.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Identity.Application.Common.Interfaces;

public interface IIdentityUnitOfWork : IUnitOfWork<DbContext>
{
	IUserRepository Users { get; }
	IStudentProfileRepository StudentProfiles { get; }
	ITeacherProfileRepository TeacherProfiles { get; }
}

// ✅ NEW: Generic Identity UnitOfWork
public interface IGenericIdentityUnitOfWork : IUnitOfWork
{
	// Inherit generic Repository<T>() method from IUnitOfWork
}