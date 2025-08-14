using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Interfaces.Repositories;
using MediatR;

namespace Identity.Application.Users.Queries.GetAllStudents;

/// <summary>
/// Handler for GetAllStudentsQuery - Updated for TPT pattern
/// </summary>
public class GetAllStudentsQueryHandler
    : IRequestHandler<GetAllStudentsQuery, GetAllStudentsResponse>
{
    private readonly IStudentRepository _studentRepository;

    public GetAllStudentsQueryHandler(IStudentRepository studentRepository)
    {
        _studentRepository = studentRepository;
    }

    public async Task<GetAllStudentsResponse> Handle(
        GetAllStudentsQuery request,
        CancellationToken cancellationToken
    )
    {
        // Get all students using new Application repository interface
        var allStudents = await _studentRepository.GetAllAsync();

        // Apply filters based on request parameters
        var filteredStudents = allStudents.AsEnumerable();

        if (request.IsProfileComplete.HasValue)
        {
            filteredStudents = filteredStudents.Where(s =>
                s.IsProfileComplete() == request.IsProfileComplete.Value
            );
        }

        if (request.HasMajor.HasValue)
        {
            filteredStudents = filteredStudents.Where(s => s.HasMajor() == request.HasMajor.Value);
        }

        if (request.IsAdult.HasValue)
        {
            filteredStudents = filteredStudents.Where(s => s.IsAdult() == request.IsAdult.Value);
        }

        var totalCount = filteredStudents.Count();

        // Manual pagination
        var pagedStudents = filteredStudents
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize);

        var studentDtos = pagedStudents.Select(student => new StudentSummaryDto
        {
            UserId = student.Id,
            Email = student.Email ?? string.Empty,
            UserName = student.UserName ?? string.Empty,
            FullName = student.FullName,
            DateOfBirth = student.DateOfBirth,
            Age = student.GetAge(),
            Major = student.Major,
            IsProfileComplete = student.IsProfileComplete(),
            HasMajor = student.HasMajor(),
            IsAdult = student.IsAdult(),
            CreatedAt = student.CreatedAt,
            LastLoginAt = student.LastLoginAt,
        });

        return new GetAllStudentsResponse(
            studentDtos,
            request.PageNumber,
            request.PageSize,
            totalCount
        );
    }
}

/// <summary>
/// Handler for SearchStudentsQuery - Updated for TPT pattern
/// </summary>
public class SearchStudentsQueryHandler
    : IRequestHandler<SearchStudentsQuery, GetAllStudentsResponse>
{
    private readonly IStudentRepository _studentRepository;

    public SearchStudentsQueryHandler(IStudentRepository studentRepository)
    {
        _studentRepository = studentRepository;
    }

    public async Task<GetAllStudentsResponse> Handle(
        SearchStudentsQuery request,
        CancellationToken cancellationToken
    )
    {
        // Get all students using new Application repository interface
        var allStudents = await _studentRepository.GetAllAsync();

        // Apply search filters
        var filteredStudents = allStudents.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(request.Major))
        {
            filteredStudents = filteredStudents.Where(s =>
                s.Major != null
                && s.Major.Contains(request.Major, StringComparison.OrdinalIgnoreCase)
            );
        }

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            filteredStudents = filteredStudents.Where(s =>
                s.FullName.Contains(request.SearchTerm, StringComparison.OrdinalIgnoreCase)
                || (
                    s.Email != null
                    && s.Email.Contains(request.SearchTerm, StringComparison.OrdinalIgnoreCase)
                )
                || (
                    s.UserName != null
                    && s.UserName.Contains(request.SearchTerm, StringComparison.OrdinalIgnoreCase)
                )
            );
        }

        var totalCount = filteredStudents.Count();

        // Manual pagination
        var pagedStudents = filteredStudents
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize);

        var studentDtos = pagedStudents.Select(student => new StudentSummaryDto
        {
            UserId = student.Id,
            Email = student.Email ?? string.Empty,
            UserName = student.UserName ?? string.Empty,
            FullName = student.FullName,
            DateOfBirth = student.DateOfBirth,
            Age = student.GetAge(),
            Major = student.Major,
            IsProfileComplete = student.IsProfileComplete(),
            HasMajor = student.HasMajor(),
            IsAdult = student.IsAdult(),
            CreatedAt = student.CreatedAt,
            LastLoginAt = student.LastLoginAt,
        });

        return new GetAllStudentsResponse(
            studentDtos,
            request.PageNumber,
            request.PageSize,
            totalCount
        );
    }
}

/// <summary>
/// Handler for GetStudentsByAgeRangeQuery - Updated for TPT pattern
/// </summary>
public class GetStudentsByAgeRangeQueryHandler
    : IRequestHandler<GetStudentsByAgeRangeQuery, GetAllStudentsResponse>
{
    private readonly IStudentRepository _studentRepository;

    public GetStudentsByAgeRangeQueryHandler(IStudentRepository studentRepository)
    {
        _studentRepository = studentRepository;
    }

    public async Task<GetAllStudentsResponse> Handle(
        GetStudentsByAgeRangeQuery request,
        CancellationToken cancellationToken
    )
    {
        // Get all students using new Application repository interface
        var allStudents = await _studentRepository.GetAllAsync();

        // Apply age range filter
        var filteredStudents = allStudents.Where(s =>
        {
            var age = s.GetAge();
            return age >= request.MinAge && age <= request.MaxAge;
        });

        var totalCount = filteredStudents.Count();

        // Manual pagination
        var pagedStudents = filteredStudents
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize);

        var studentDtos = pagedStudents.Select(student => new StudentSummaryDto
        {
            UserId = student.Id,
            Email = student.Email ?? string.Empty,
            UserName = student.UserName ?? string.Empty,
            FullName = student.FullName,
            DateOfBirth = student.DateOfBirth,
            Age = student.GetAge(),
            Major = student.Major,
            IsProfileComplete = student.IsProfileComplete(),
            HasMajor = student.HasMajor(),
            IsAdult = student.IsAdult(),
            CreatedAt = student.CreatedAt,
            LastLoginAt = student.LastLoginAt,
        });

        return new GetAllStudentsResponse(
            studentDtos,
            request.PageNumber,
            request.PageSize,
            totalCount
        );
    }
}
