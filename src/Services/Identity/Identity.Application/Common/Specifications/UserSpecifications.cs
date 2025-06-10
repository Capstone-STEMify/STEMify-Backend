using Infrastructure.Common;
using Identity.Domain.Entities;
using Identity.Domain.Enums;
using Identity.Domain.ValueObjects;

namespace Identity.Application.Common.Specifications
{
	public class UserByEmailSpecification : BaseSpecification<User>
	{
		public UserByEmailSpecification(Email email)
			: base(u => u.Email == email)
		{
		}
	}

	public class UserByUserNameSpecification : BaseSpecification<User>
	{
		public UserByUserNameSpecification(UserName userName)
			: base(u => u.UserName == userName)
		{
		}
	}

	public class ActiveUsersSpecification : BaseSpecification<User>
	{
		public ActiveUsersSpecification()
			: base(u => u.Status == UserStatus.Active)
		{
			AddOrderBy(u => u.UserName.Value);
		}
	}

	public class UsersByRoleSpecification : BaseSpecification<User>
	{
		public UsersByRoleSpecification(UserRole role)
			: base(u => u.Role == role)
		{
			AddOrderBy(u => u.CreatedAt);
		}
	}

	public class UniqueEmailSpecification : BaseSpecification<User>
	{
		public UniqueEmailSpecification(Email email, Guid? excludeUserId = null)
			: base(u => u.Email == email && (excludeUserId == null || u.Id != excludeUserId))
		{
		}
	}

	public class UniqueUserNameSpecification : BaseSpecification<User>
	{
		public UniqueUserNameSpecification(UserName userName, Guid? excludeUserId = null)
			: base(u => u.UserName == userName && (excludeUserId == null || u.Id != excludeUserId))
		{
		}
	}

	public class UserWithProfileSpecification : BaseSpecification<User>
	{
		public UserWithProfileSpecification(Guid userId)
			: base(u => u.Id == userId)
		{
			AddInclude(u => u.TeacherProfile);
			AddInclude(u => u.StudentProfile);
		}
	}
}