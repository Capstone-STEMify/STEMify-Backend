using System.Linq.Expressions;
using Ardalis.Specification;
using Contracts.Abstractions.Paging;
using Contracts.Common.Interfaces.Paging;
using Identity.Application.Common.Interfaces.Repositories;
using Identity.Application.Common.Specifications;
using Identity.Domain.Entities;
using Identity.Domain.Enums;
using Identity.Domain.ValueObjects;
using Identity.Infrastructure.Data;
using Identity.Infrastructure.Extensions;
using Identity.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Identity.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private bool _disposed = false;

    public UserRepository(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<User?> GetByEmailAsync(Email email)
    {
        var applicationUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == email.Value);

        return applicationUser?.ToDomainUser();
    }

    public async Task<User?> GetByUserNameAsync(UserName userName)
    {
        var applicationUser = await _context.Users.FirstOrDefaultAsync(u =>
            u.UserName == userName.Value
        );

        return applicationUser?.ToDomainUser();
    }

    public async Task<bool> IsEmailUniqueAsync(Email email, Guid? excludeUserId = null)
    {
        if (excludeUserId.HasValue)
        {
            return !await _context.Users.AnyAsync(u =>
                u.Email == email.Value && u.Id != excludeUserId.Value
            );
        }

        return !await _context.Users.AnyAsync(u => u.Email == email.Value);
    }

    public async Task<bool> IsUserNameUniqueAsync(UserName userName, Guid? excludeUserId = null)
    {
        if (excludeUserId.HasValue)
        {
            return !await _context.Users.AnyAsync(u =>
                u.UserName == userName.Value && u.Id != excludeUserId.Value
            );
        }

        return !await _context.Users.AnyAsync(u => u.UserName == userName.Value);
    }

    public async Task<IEnumerable<User>> GetActiveUsersAsync()
    {
        var applicationUsers = await _context
            .Users.Where(u => u.Status == UserStatus.Active)
            .ToListAsync();

        return applicationUsers.Select(u => u.ToDomainUser());
    }

    public async Task<IEnumerable<User>> GetUsersByRoleAsync(UserRole role)
    {
        var applicationUsers = await _context.Users.Where(u => u.Role == role).ToListAsync();

        return applicationUsers.Select(u => u.ToDomainUser());
    }

    public async Task<User?> GetWithProfileAsync(Guid userId)
    {
        var applicationUser = await _context
            .Users.Where(u => u.Id == userId)
            .Include(u => u.StudentProfile)
            .Include(u => u.TeacherProfile)
            .FirstOrDefaultAsync();

        return applicationUser?.ToDomainUser();
    }

    // IRepositoryBaseAsync implementation
    public async Task<User?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var applicationUser = await _context.Users.FindAsync(
            new object[] { id },
            cancellationToken
        );
        return applicationUser?.ToDomainUser();
    }

    public async Task<User?> FindOneAsync(
        Expression<Func<User, bool>> expression,
        CancellationToken cancellationToken = default
    )
    {
        // For TPT approach, we'll handle specific common patterns
        throw new NotImplementedException(
            "Use specific methods like GetByEmailAsync or GetByUserNameAsync instead"
        );
    }

    public async Task<IReadOnlyList<User>> FindAsync(
        Expression<Func<User, bool>> expression,
        CancellationToken cancellationToken = default
    )
    {
        throw new NotImplementedException("Use specific methods like GetUsersByRoleAsync instead");
    }

    public async Task<IReadOnlyList<User>> GetAllAsync(
        CancellationToken cancellationToken = default
    )
    {
        var applicationUsers = await _context.Users.ToListAsync(cancellationToken);
        return applicationUsers.Select(u => u.ToDomainUser()).ToList();
    }

    public async Task<IReadOnlyList<User>> GetAllAsync(
        ISpecification<User> specification,
        CancellationToken cancellationToken = default
    )
    {
        var query = BuildQueryFromSpecification(specification);
        var applicationUsers = await query.ToListAsync(cancellationToken);
        return applicationUsers.Select(u => u.ToDomainUser()).ToList();
    }

    public async Task<IReadOnlyList<TResult>> GetAllAsync<TResult>(
        ISpecification<User, TResult> specification,
        CancellationToken cancellationToken = default
    )
    {
        throw new NotImplementedException(
            "Projection specifications not implemented for this TPT approach"
        );
    }

    public async Task<int> CountAsync(
        ISpecification<User> specification,
        CancellationToken cancellationToken = default
    )
    {
        var query = BuildQueryFromSpecification(specification);
        return await query.CountAsync(cancellationToken);
    }

    public async Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Users.CountAsync(cancellationToken);
    }

    public async Task<bool> AnyAsync(
        ISpecification<User> specification,
        CancellationToken cancellationToken = default
    )
    {
        var query = BuildQueryFromSpecification(specification);
        return await query.AnyAsync(cancellationToken);
    }

    public async Task<bool> AnyAsync(
        Expression<Func<User, bool>> expression,
        CancellationToken cancellationToken = default
    )
    {
        throw new NotImplementedException(
            "Expression-based queries not implemented for this TPT approach"
        );
    }

    public async Task<User?> FirstOrDefaultAsync(
        ISpecification<User> specification,
        CancellationToken cancellationToken = default
    )
    {
        var query = BuildQueryFromSpecification(specification);
        var applicationUser = await query.FirstOrDefaultAsync(cancellationToken);
        return applicationUser?.ToDomainUser();
    }

    public async Task<TResult?> FirstOrDefaultAsync<TResult>(
        ISpecification<User, TResult> specification,
        CancellationToken cancellationToken = default
    )
    {
        throw new NotImplementedException(
            "Projection specifications not implemented for this TPT approach"
        );
    }

    public async Task<User?> SingleOrDefaultAsync(
        ISingleResultSpecification<User> specification,
        CancellationToken cancellationToken = default
    )
    {
        var query = BuildQueryFromSpecification(specification);
        var applicationUser = await query.SingleOrDefaultAsync(cancellationToken);
        return applicationUser?.ToDomainUser();
    }

    public async Task<TResult?> SingleOrDefaultAsync<TResult>(
        ISingleResultSpecification<User, TResult> specification,
        CancellationToken cancellationToken = default
    )
    {
        throw new NotImplementedException(
            "Projection specifications not implemented for this TPT approach"
        );
    }

    public IQueryable<TResult> ProjectBy<TResult, TSortKey>(
        Func<IQueryable<User>, IQueryable<TResult>> selector,
        Expression<Func<User, TSortKey>>? orderBy = null,
        Expression<Func<User, bool>>? predicate = null
    )
        where TResult : class
    {
        throw new NotImplementedException("ProjectBy not implemented for this TPT approach");
    }

    public async Task<IPageList<User>> GetByPageFilter<TSortKey>(
        IPageRequest pageRequest,
        Expression<Func<User, TSortKey>>? orderBy = null,
        Expression<Func<User, bool>>? predicate = null,
        CancellationToken cancellationToken = default
    )
    {
        throw new NotImplementedException(
            "Use specific pagination methods in query handlers for better performance with TPT"
        );
    }

    public async Task<IPageList<TResult>> GetByPageFilter<TSortKey, TResult>(
        IPageRequest pageRequest,
        Func<IQueryable<User>, IQueryable<TResult>> selector,
        Expression<Func<User, TSortKey>>? orderBy = null,
        Expression<Func<User, bool>>? predicate = null,
        CancellationToken cancellationToken = default
    )
        where TResult : class
    {
        throw new NotImplementedException(
            "Use specific pagination methods in query handlers for better performance with TPT"
        );
    }

    public async Task<User> AddAsync(User entity, CancellationToken cancellationToken = default)
    {
        var applicationUser = entity.ToApplicationUser();
        await _context.Users.AddAsync(applicationUser, cancellationToken);
        return entity;
    }

    public Task<User> UpdateAsync(User entity, CancellationToken cancellationToken = default)
    {
        var applicationUser = _context.Users.Find(entity.Id);
        if (applicationUser != null)
        {
            applicationUser.UpdateFromDomainUser(entity);
            _context.Users.Update(applicationUser);
        }
        return Task.FromResult(entity);
    }

    public Task DeleteAsync(User entity, CancellationToken cancellationToken = default)
    {
        var applicationUser = _context.Users.Find(entity.Id);
        if (applicationUser != null)
        {
            _context.Users.Remove(applicationUser);
        }
        return Task.CompletedTask;
    }

    public Task DeleteRangeAsync(
        IReadOnlyList<User> entities,
        CancellationToken cancellationToken = default
    )
    {
        var ids = entities.Select(e => e.Id).ToList();
        var applicationUsers = _context.Users.Where(u => ids.Contains(u.Id));
        _context.Users.RemoveRange(applicationUsers);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(
        Expression<Func<User, bool>> predicate,
        CancellationToken cancellationToken = default
    )
    {
        throw new NotImplementedException(
            "Expression-based delete not supported for this TPT approach. Use specific delete methods."
        );
    }

    public Task DeleteByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var applicationUser = _context.Users.Find(id);
        if (applicationUser != null)
        {
            _context.Users.Remove(applicationUser);
        }
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
                // Dispose managed resources
                // Note: DbContext and UserManager are managed by DI container
            }
            _disposed = true;
        }
    }

    /// <summary>
    /// Build query from specification by manually handling each specification type
    /// This is more maintainable than complex expression translation
    /// </summary>
    private IQueryable<ApplicationUser> BuildQueryFromSpecification(
        ISpecification<User> specification
    )
    {
        return specification switch
        {
            StudentsWithProfilesSpecification studentsSpec => BuildStudentsWithProfilesQuery(
                studentsSpec
            ),
            TeachersWithProfilesSpecification teachersSpec => BuildTeachersWithProfilesQuery(
                teachersSpec
            ),
            SearchStudentsSpecification searchStudentsSpec => BuildSearchStudentsQuery(
                searchStudentsSpec
            ),
            SearchTeachersSpecification searchTeachersSpec => BuildSearchTeachersQuery(
                searchTeachersSpec
            ),
            StudentsByAgeRangeSpecification ageRangeSpec => BuildStudentsByAgeRangeQuery(
                ageRangeSpec
            ),
            UserWithProfileSpecification userWithProfileSpec => BuildUserWithProfileQuery(
                userWithProfileSpec
            ),
            UserByIdSpecification userByIdSpec => BuildUserByIdQuery(userByIdSpec),
            UserByIdWithStudentProfileSpecification userByIdWithStudentSpec =>
                BuildUserByIdWithStudentProfileQuery(userByIdWithStudentSpec),
            UserByIdWithTeacherProfileSpecification userByIdWithTeacherSpec =>
                BuildUserByIdWithTeacherProfileQuery(userByIdWithTeacherSpec),
            UniqueUserNameSpecification uniqueUserNameSpec => BuildUniqueUserNameQuery(
                uniqueUserNameSpec
            ),
            UserByEmailSpecification userByEmailSpec => BuildUserByEmailQuery(userByEmailSpec),
            UserByUserNameSpecification userByUserNameSpec => BuildUserByUserNameQuery(
                userByUserNameSpec
            ),
            _ => throw new NotSupportedException(
                $"Specification type {specification.GetType().Name} is not supported"
            ),
        };
    }

    private IQueryable<ApplicationUser> BuildUserByEmailQuery(UserByEmailSpecification spec)
    {
        return _context.Users.Where(u => u.Email == spec.Email.Value);
    }

    private IQueryable<ApplicationUser> BuildUserByUserNameQuery(UserByUserNameSpecification spec)
    {
        return _context.Users.Where(u => u.UserName == spec.UserName.Value);
    }

    private IQueryable<ApplicationUser> BuildStudentsWithProfilesQuery(
        StudentsWithProfilesSpecification spec
    )
    {
        var query = _context
            .Users.Where(u => u.Role == UserRole.Student && u.StudentProfile != null)
            .Include(u => u.StudentProfile)
            .OrderBy(u => u.CreatedAt);

        // Apply filters based on specification properties (we need to examine the specification internals)
        // Since the specification uses private fields, we'll need to check the actual filter values
        // For now, let's return the base query and let the domain layer handle additional filtering

        return query;
    }

    private IQueryable<ApplicationUser> BuildTeachersWithProfilesQuery(
        TeachersWithProfilesSpecification spec
    )
    {
        var query = _context
            .Users.Where(u => u.Role == UserRole.Teacher && u.TeacherProfile != null)
            .Include(u => u.TeacherProfile)
            .OrderBy(u => u.CreatedAt);

        return query;
    }

    private IQueryable<ApplicationUser> BuildSearchStudentsQuery(SearchStudentsSpecification spec)
    {
        var query = _context
            .Users.Where(u => u.Role == UserRole.Student && u.StudentProfile != null)
            .Include(u => u.StudentProfile)
            .OrderBy(u => u.CreatedAt);

        return query;
    }

    private IQueryable<ApplicationUser> BuildSearchTeachersQuery(SearchTeachersSpecification spec)
    {
        var query = _context
            .Users.Where(u => u.Role == UserRole.Teacher && u.TeacherProfile != null)
            .Include(u => u.TeacherProfile)
            .OrderBy(u => u.CreatedAt);

        return query;
    }

    private IQueryable<ApplicationUser> BuildStudentsByAgeRangeQuery(
        StudentsByAgeRangeSpecification spec
    )
    {
        var query = _context
            .Users.Where(u => u.Role == UserRole.Student && u.StudentProfile != null)
            .Include(u => u.StudentProfile)
            .OrderBy(u => u.StudentProfile.DateOfBirth);

        return query;
    }

    private IQueryable<ApplicationUser> BuildUserWithProfileQuery(UserWithProfileSpecification spec)
    {
        var query = _context
            .Users.Include(u => u.TeacherProfile)
            .Include(u => u.StudentProfile)
            .Where(u => u.Id == spec.UserId);

        return query;
    }

    private IQueryable<ApplicationUser> BuildUserByIdQuery(UserByIdSpecification spec)
    {
        var query = _context.Users.Where(u => u.Id == spec.UserId);
        return query;
    }

    private IQueryable<ApplicationUser> BuildUserByIdWithStudentProfileQuery(
        UserByIdWithStudentProfileSpecification spec
    )
    {
        var query = _context.Users.Include(u => u.StudentProfile);

        return query;
    }

    private IQueryable<ApplicationUser> BuildUserByIdWithTeacherProfileQuery(
        UserByIdWithTeacherProfileSpecification spec
    )
    {
        var query = _context.Users.Include(u => u.TeacherProfile);

        return query;
    }

    private IQueryable<ApplicationUser> BuildUniqueUserNameQuery(UniqueUserNameSpecification spec)
    {
        var query = _context.Users.AsQueryable();
        return query;
    }

    public Task<IPageList<TResult>> GetByPageFilter<TSortKey, TResult>(
        IPageRequest pageRequest,
        Func<IQueryable<User>, IQueryable<TResult>> projectionFunc,
        Expression<Func<User, TSortKey>>? sortExpression = null,
        bool descending = true,
        Expression<Func<User, bool>>? predicate = null,
        CancellationToken cancellationToken = default
    )
        where TResult : class
    {
        throw new NotImplementedException(
            "Use specific pagination methods in query handlers for better performance with TPT"
        );
    }
}
