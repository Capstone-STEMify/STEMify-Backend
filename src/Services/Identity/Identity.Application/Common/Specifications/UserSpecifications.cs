using Ardalis.Specification;
using Identity.Domain.Entities;
using Identity.Domain.Enums;
using Identity.Domain.ValueObjects;

namespace Identity.Application.Common.Specifications
{
    public class UserByEmailSpecification : Specification<User>
    {
        public UserByEmailSpecification(Email email)
        {
            Query.Where(u => u.Email == email);
        }
    }

    public class UserByUserNameSpecification : Specification<User>
    {
        public UserByUserNameSpecification(UserName userName)
        {
            Query.Where(u => u.UserName == userName);
        }
    }

    public class ActiveUsersSpecification : Specification<User>
    {
        public ActiveUsersSpecification()
        {
            Query.Where(u => u.Status == UserStatus.Active)
                 .OrderBy(u => u.UserName.Value);
        }
    }

    public class UsersByRoleSpecification : Specification<User>
    {
        public UsersByRoleSpecification(UserRole role)
        {
            Query.Where(u => u.Role == role)
                 .OrderBy(u => u.CreatedAt);
        }
    }

    public class UniqueEmailSpecification : Specification<User>
    {
        public UniqueEmailSpecification(Email email, Guid? excludeUserId = null)
        {
            if (excludeUserId.HasValue)
            {
                Query.Where(u => u.Email == email && u.Id != excludeUserId.Value);
            }
            else
            {
                Query.Where(u => u.Email == email);
            }
        }
    }

    public class UniqueUserNameSpecification : Specification<User>
    {
        public UniqueUserNameSpecification(UserName userName, Guid? excludeUserId = null)
        {
            if (excludeUserId.HasValue)
            {
                Query.Where(u => u.UserName == userName && u.Id != excludeUserId.Value);
            }
            else
            {
                Query.Where(u => u.UserName == userName);
            }
        }
    }

    public class UserWithProfileSpecification : Specification<User>
    {
        public UserWithProfileSpecification(Guid userId)
        {
            Query.Where(u => u.Id == userId)
                 .Include(u => u.TeacherProfile)
                 .Include(u => u.StudentProfile);
        }
    }
}