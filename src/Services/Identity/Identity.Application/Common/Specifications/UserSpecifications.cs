using Ardalis.Specification;
using Identity.Domain.Entities;
using Identity.Domain.Enums;
using Identity.Domain.ValueObjects;

namespace Identity.Application.Common.Specifications
{
    public class UserByEmailSpecification : Specification<User>
    {
        public Email Email { get; }
        public UserByEmailSpecification(Email email)
        {
            Email = email;
            Query.Where(u => u.Email == email);
        }
    }

    public class UserByUserNameSpecification : Specification<User>
    {
        public UserName UserName { get; }
        public UserByUserNameSpecification(UserName userName)
        {
            UserName = userName;
            Query.Where(u => u.UserName == userName);
        }
    }

    public class ActiveUsersSpecification : Specification<User>
    {
        public ActiveUsersSpecification()
        {
            Query.Where(u => u.Status == UserStatus.Active).OrderBy(u => u.UserName.Value);
        }
    }

    public class UsersByRoleSpecification : Specification<User>
    {
        public UsersByRoleSpecification(UserRole role)
        {
            Query.Where(u => u.Role == role).OrderBy(u => u.CreatedAt);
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
        public Guid UserId { get; }

        public UserWithProfileSpecification(Guid userId)
        {
            UserId = userId;
            Query
                .Where(u => u.Id == userId)
                .Include(u => u.TeacherProfile)
                .Include(u => u.StudentProfile);
        }
    }

    public class UserByIdSpecification : Specification<User>
    {
        public Guid UserId { get; }

        public UserByIdSpecification(Guid userId)
        {
            UserId = userId;
            Query.Where(u => u.Id == userId);
        }
    }

    public class UserByIdWithTeacherProfileSpecification : Specification<User>
    {
        public UserByIdWithTeacherProfileSpecification(Guid userId)
        {
            Query.Where(u => u.Id == userId).Include(u => u.TeacherProfile);
        }
    }

    public class UserByIdWithStudentProfileSpecification : Specification<User>
    {
        public UserByIdWithStudentProfileSpecification(Guid userId)
        {
            Query.Where(u => u.Id == userId).Include(u => u.StudentProfile);
        }
    }

    public class TeachersWithProfilesSpecification : Specification<User>
    {
        public TeachersWithProfilesSpecification(
            bool? isProfileComplete = null,
            bool? hasSpecialization = null
        )
        {
            Query
                .Where(u => u.Role == UserRole.Teacher && u.TeacherProfile != null)
                .Include(u => u.TeacherProfile)
                .OrderBy(u => u.CreatedAt);

            if (isProfileComplete.HasValue)
            {
                if (isProfileComplete.Value)
                {
                    Query.Where(u =>
                        u.TeacherProfile != null
                        && !string.IsNullOrEmpty(u.TeacherProfile.Bio)
                        && !string.IsNullOrEmpty(u.TeacherProfile.Specialization)
                    );
                }
                else
                {
                    Query.Where(u =>
                        u.TeacherProfile == null
                        || string.IsNullOrEmpty(u.TeacherProfile.Bio)
                        || string.IsNullOrEmpty(u.TeacherProfile.Specialization)
                    );
                }
            }

            if (hasSpecialization.HasValue)
            {
                if (hasSpecialization.Value)
                {
                    Query.Where(u =>
                        u.TeacherProfile != null
                        && !string.IsNullOrEmpty(u.TeacherProfile.Specialization)
                    );
                }
                else
                {
                    Query.Where(u =>
                        u.TeacherProfile == null
                        || string.IsNullOrEmpty(u.TeacherProfile.Specialization)
                    );
                }
            }
        }
    }

    public class StudentsWithProfilesSpecification : Specification<User>
    {
        public StudentsWithProfilesSpecification(
            bool? isProfileComplete = null,
            bool? hasMajor = null,
            bool? isAdult = null
        )
        {
            Query
                .Where(u => u.Role == UserRole.Student && u.StudentProfile != null)
                .Include(u => u.StudentProfile)
                .OrderBy(u => u.CreatedAt);

            if (isProfileComplete.HasValue)
            {
                if (isProfileComplete.Value)
                {
                    Query.Where(u =>
                        u.StudentProfile != null
                        && !string.IsNullOrEmpty(u.StudentProfile.Bio)
                        && !string.IsNullOrEmpty(u.StudentProfile.Major)
                    );
                }
                else
                {
                    Query.Where(u =>
                        u.StudentProfile == null
                        || string.IsNullOrEmpty(u.StudentProfile.Bio)
                        || string.IsNullOrEmpty(u.StudentProfile.Major)
                    );
                }
            }

            if (hasMajor.HasValue)
            {
                if (hasMajor.Value)
                {
                    Query.Where(u =>
                        u.StudentProfile != null && !string.IsNullOrEmpty(u.StudentProfile.Major)
                    );
                }
                else
                {
                    Query.Where(u =>
                        u.StudentProfile == null || string.IsNullOrEmpty(u.StudentProfile.Major)
                    );
                }
            }

            if (isAdult.HasValue)
            {
                var cutoffDate = DateTime.Today.AddYears(-18);
                if (isAdult.Value)
                {
                    Query.Where(u =>
                        u.StudentProfile != null && u.StudentProfile.DateOfBirth <= cutoffDate
                    );
                }
                else
                {
                    Query.Where(u =>
                        u.StudentProfile != null && u.StudentProfile.DateOfBirth > cutoffDate
                    );
                }
            }
        }
    }

    public class SearchTeachersSpecification : Specification<User>
    {
        public SearchTeachersSpecification(string? specialization = null, string? searchTerm = null)
        {
            Query
                .Where(u => u.Role == UserRole.Teacher && u.TeacherProfile != null)
                .Include(u => u.TeacherProfile)
                .OrderBy(u => u.CreatedAt);

            if (!string.IsNullOrEmpty(specialization))
            {
                Query.Where(u =>
                    u.TeacherProfile != null
                    && u.TeacherProfile.Specialization != null
                    && u.TeacherProfile.Specialization.Contains(specialization)
                );
            }

            if (!string.IsNullOrEmpty(searchTerm))
            {
                Query.Where(u =>
                    u.TeacherProfile != null
                    && (
                        u.TeacherProfile.FirstName.Contains(searchTerm)
                        || u.TeacherProfile.LastName.Contains(searchTerm)
                        || (
                            u.TeacherProfile.Bio != null
                            && u.TeacherProfile.Bio.Contains(searchTerm)
                        )
                        || (
                            u.TeacherProfile.Specialization != null
                            && u.TeacherProfile.Specialization.Contains(searchTerm)
                        )
                    )
                );
            }
        }
    }

    public class SearchStudentsSpecification : Specification<User>
    {
        public SearchStudentsSpecification(string? major = null, string? searchTerm = null)
        {
            Query
                .Where(u => u.Role == UserRole.Student && u.StudentProfile != null)
                .Include(u => u.StudentProfile)
                .OrderBy(u => u.CreatedAt);

            if (!string.IsNullOrEmpty(major))
            {
                Query.Where(u =>
                    u.StudentProfile != null
                    && u.StudentProfile.Major != null
                    && u.StudentProfile.Major.Contains(major)
                );
            }

            if (!string.IsNullOrEmpty(searchTerm))
            {
                Query.Where(u =>
                    u.StudentProfile != null
                    && (
                        u.StudentProfile.FirstName.Contains(searchTerm)
                        || u.StudentProfile.LastName.Contains(searchTerm)
                        || (
                            u.StudentProfile.Bio != null
                            && u.StudentProfile.Bio.Contains(searchTerm)
                        )
                        || (
                            u.StudentProfile.Major != null
                            && u.StudentProfile.Major.Contains(searchTerm)
                        )
                    )
                );
            }
        }
    }

    public class StudentsByAgeRangeSpecification : Specification<User>
    {
        public StudentsByAgeRangeSpecification(int? minAge = null, int? maxAge = null)
        {
            Query
                .Where(u => u.Role == UserRole.Student && u.StudentProfile != null)
                .Include(u => u.StudentProfile)
                .OrderBy(u => u.StudentProfile.DateOfBirth);

            if (minAge.HasValue)
            {
                var maxBirthDate = DateTime.Today.AddYears(-minAge.Value);
                Query.Where(u =>
                    u.StudentProfile != null && u.StudentProfile.DateOfBirth <= maxBirthDate
                );
            }

            if (maxAge.HasValue)
            {
                var minBirthDate = DateTime.Today.AddYears(-maxAge.Value - 1);
                Query.Where(u =>
                    u.StudentProfile != null && u.StudentProfile.DateOfBirth > minBirthDate
                );
            }
        }
    }
}
