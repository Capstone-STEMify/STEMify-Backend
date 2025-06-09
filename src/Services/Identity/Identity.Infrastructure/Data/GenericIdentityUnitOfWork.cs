using Identity.Application.Common.Interfaces;
using Infrastructure.Common;
using Contracts.Common.Interfaces;

namespace Identity.Infrastructure.Data;

/// <summary>
/// Generic Identity Unit of Work implementation
/// </summary>
public class GenericIdentityUnitOfWork : GenericUnitOfWork<ApplicationDbContext>, IGenericIdentityUnitOfWork
{
	public GenericIdentityUnitOfWork(ApplicationDbContext context) : base(context)
	{
	}
}