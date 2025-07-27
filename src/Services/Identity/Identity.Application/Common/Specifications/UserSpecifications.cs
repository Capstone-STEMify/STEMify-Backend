using Ardalis.Specification;
using Identity.Domain.Entities;
using Identity.Domain.Enums;

namespace Identity.Application.Common.Specifications
{
    public class UserByEmailSpecification : Specification<ApplicationUser>
    {
        public UserByEmailSpecification(string email)
        {
            Email = email;
            Query.Where(u => u.Email == email);
        }
    }

    public class UserByUserNameSpecification : Specification<ApplicationUser>
    {
        public UserByUserNameSpecification(string userName)
        {
            UserName = userName;
            Query.Where(u => u.UserName == userName);
        }
    }

    public class ActiveUsersSpecification : Specification<ApplicationUser>
    {
        public ActiveUsersSpecification()
        {
            Query.Where(u => u.Status == UserStatus.Active).OrderBy(u => u.UserName);
        }
    }

    public class UsersByRoleSpecification : Specification<ApplicationUser>
    {
        public UsersByRoleSpecification(UserRole role)
        {
            Query.Where(u => u.Role == role).OrderBy(u => u.CreatedAt);
        }
    }

    public class UniqueEmailSpecification : Specification<ApplicationUser>
    {
        public UniqueEmailSpecification(string email, Guid? excludeUserId = null)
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

    public class UniqueUserNameSpecification : Specification<ApplicationUser>
    {
        public UniqueUserNameSpecification(string userName, Guid? excludeUserId = null)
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

    public class UserWithProfileSpecification : Specification<ApplicationUser>
    {
        public Guid UserId { get; }

        public UserWithProfileSpecification(Guid userId)
        {
            UserId = userId;
            Query.Where(u => u.Id == userId);
        }
    }

    public class UserByIdSpecification : Specification<ApplicationUser>
    {
        public Guid UserId { get; }

        public UserByIdSpecification(Guid userId)
        {
            UserId = userId;
            Query.Where(u => u.Id == userId);
        }
    }

    public class TeacherByIdSpecification : Specification<Teacher>
    {
        public TeacherByIdSpecification(Guid userId)
        {
            Query.Where(u => u.Id == userId);
        }
    }

    public class StudentByIdSpecification : Specification<Student>
    {
        public StudentByIdSpecification(Guid userId)
        {
            Query.Where(u => u.Id == userId);
        }
    }

    public class TeachersWithProfilesSpecification : Specification<Teacher>
    {
        public TeachersWithProfilesSpecification(
            bool? isProfileComplete = null,
            bool? hasSpecialization = null
        )
        {
            Query.OrderBy(u => u.CreatedAt);

            if (isProfileComplete.HasValue)
            {
                if (isProfileComplete.Value)
                {
                    Query.Where(u =>
                        !string.IsNullOrEmpty(u.Bio)
                        && !string.IsNullOrEmpty(u.Specialization)
                    );
                }
                else
                {
                    Query.Where(u =>
                        string.IsNullOrEmpty(u.Bio)
                        || string.IsNullOrEmpty(u.Specialization)
                    );
                }
            }

            if (hasSpecialization.HasValue)
            {
                if (hasSpecialization.Value)
                {
                    Query.Where(u => !string.IsNullOrEmpty(u.Specialization));
                }
                else
                {
                    Query.Where(u => string.IsNullOrEmpty(u.Specialization));
                }
            }
        }
    }

    public class StudentsWithProfilesSpecification : Specification<Student>
    {
        public StudentsWithProfilesSpecification(
            bool? isProfileComplete = null,
            bool? hasMajor = null,
            bool? isAdult = null
        )
        {
            Query.OrderBy(u => u.CreatedAt);

            if (isProfileComplete.HasValue)
            {
                if (isProfileComplete.Value)
                {
                    Query.Where(u =>
                        !string.IsNullOrEmpty(u.Bio)
                        && !string.IsNullOrEmpty(u.Major)
                    );
                }
                else
                {
                    Query.Where(u =>
                        string.IsNullOrEmpty(u.Bio)
                        || string.IsNullOrEmpty(u.Major)
                    );
                }
            }

            if (hasMajor.HasValue)
            {
                if (hasMajor.Value)
                {
                    Query.Where(u => !string.IsNullOrEmpty(u.Major));
                }
                else
                {
                    Query.Where(u => string.IsNullOrEmpty(u.Major));
                }
            }

            if (isAdult.HasValue)
            {
                var cutoffDate = DateTime.Today.AddYears(-18);
                if (isAdult.Value)
                {
                    Query.Where(u => u.DateOfBirth <= cutoffDate);
                }
                else
                {
                    Query.Where(u => u.DateOfBirth > cutoffDate);
                }
            }
        }
    }

    public class SearchTeachersSpecification : Specification<Teacher>
    {
        public SearchTeachersSpecification(string? specialization = null, string? searchTerm = null)
        {
            Query.OrderBy(u => u.CreatedAt);

            if (!string.IsNullOrEmpty(specialization))
            {
                Query.Where(u =>
                    u.Specialization != null
                    && u.Specialization.Contains(specialization)
                );
            }

            if (!string.IsNullOrEmpty(searchTerm))
            {
                Query.Where(u =>
                    u.FirstName.Contains(searchTerm)
                    || u.LastName.Contains(searchTerm)
                    || (u.Bio != null && u.Bio.Contains(searchTerm))
                    || (u.Specialization != null && u.Specialization.Contains(searchTerm))
                );
            }
        }
    }

    public class SearchStudentsSpecification : Specification<Student>
    {
        public SearchStudentsSpecification(string? major = null, string? searchTerm = null)
        {
            Query.OrderBy(u => u.CreatedAt);

            if (!string.IsNullOrEmpty(major))
            {
                Query.Where(u =>
                    u.Major != null && u.Major.Contains(major)
                );
            }

            if (!string.IsNullOrEmpty(searchTerm))
            {
                Query.Where(u =>
                    u.FirstName.Contains(searchTerm)
                    || u.LastName.Contains(searchTerm)
                    || (u.Bio != null && u.Bio.Contains(searchTerm))
                    || (u.Major != null && u.Major.Contains(searchTerm))
                );
            }
        }
    }

    public class StudentsByAgeRangeSpecification : Specification<Student>
    {
        public StudentsByAgeRangeSpecification(int? minAge = null, int? maxAge = null)
        {
            Query.OrderBy(u => u.DateOfBirth);

            if (minAge.HasValue)
            {
                var maxBirthDate = DateTime.Today.AddYears(-minAge.Value);
                Query.Where(u => u.DateOfBirth <= maxBirthDate);
            }

            if (maxAge.HasValue)
            {
                var minBirthDate = DateTime.Today.AddYears(-maxAge.Value - 1);
                Query.Where(u => u.DateOfBirth > minBirthDate);
            }
        }
    }

    // Legacy compatibility specifications (temporary)
    public class UserByIdWithTeacherProfileSpecification : Specification<ApplicationUser>
    {
        public UserByIdWithTeacherProfileSpecification(Guid userId)
        {
            Query.Where(u => u.Id == userId && u.Role == UserRole.Teacher);
        }
    }

    public class UserByIdWithStudentProfileSpecification : Specification<ApplicationUser>
    {
        public UserByIdWithStudentProfileSpecification(Guid userId)
        {
            Query.Where(u => u.Id == userId && u.Role == UserRole.Student);
        }
    }
}
