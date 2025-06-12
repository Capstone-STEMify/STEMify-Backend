using Identity.Application.Common.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;
using Contracts.Abstractions.Persistence.EfCore;

namespace Identity.Application.Common.Interfaces;

public interface IIdentityUnitOfWork : IEfUnitOfWork
{
	IUserRepository Users { get; }
	IStudentProfileRepository StudentProfiles { get; }
	ITeacherProfileRepository TeacherProfiles { get; }
}

