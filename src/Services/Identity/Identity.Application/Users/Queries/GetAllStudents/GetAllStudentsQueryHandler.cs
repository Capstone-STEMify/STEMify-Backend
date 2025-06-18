using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Specifications;
using MediatR;

namespace Identity.Application.Users.Queries.GetAllStudents;

/// <summary>
/// Handler for GetAllStudentsQuery
/// </summary>
public class GetAllStudentsQueryHandler
    : IRequestHandler<GetAllStudentsQuery, GetAllStudentsResponse>
{
    private readonly IIdentityUnitOfWork _unitOfWork;

    public GetAllStudentsQueryHandler(IIdentityUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<GetAllStudentsResponse> Handle(
        GetAllStudentsQuery request,
        CancellationToken cancellationToken
    )
    {
        var spec = new StudentsWithProfilesSpecification(
            request.IsProfileComplete,
            request.HasMajor,
            request.IsAdult
        );

        var totalCount = await _unitOfWork.Users.CountAsync(spec, cancellationToken);
        var allStudents = await _unitOfWork.Users.GetAllAsync(spec, cancellationToken);

        // Manual pagination
        var pagedStudents = allStudents
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize);

        var studentDtos = pagedStudents.Select(student => new StudentSummaryDto
        {
            UserId = student.Id,
            Email = student.Email.Value,
            UserName = student.UserName.Value,
            FullName = student.StudentProfile?.FullName ?? string.Empty,
            DateOfBirth = student.StudentProfile?.DateOfBirth ?? default,
            Age = student.StudentProfile?.GetAge() ?? 0,
            Major = student.StudentProfile?.Major,
            IsProfileComplete = student.StudentProfile?.IsProfileComplete() ?? false,
            HasMajor = student.StudentProfile?.HasMajor() ?? false,
            IsAdult = student.StudentProfile?.IsAdult() ?? false,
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
/// Handler for SearchStudentsQuery
/// </summary>
public class SearchStudentsQueryHandler
    : IRequestHandler<SearchStudentsQuery, GetAllStudentsResponse>
{
    private readonly IIdentityUnitOfWork _unitOfWork;

    public SearchStudentsQueryHandler(IIdentityUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<GetAllStudentsResponse> Handle(
        SearchStudentsQuery request,
        CancellationToken cancellationToken
    )
    {
        var spec = new SearchStudentsSpecification(request.Major, request.SearchTerm);

        var totalCount = await _unitOfWork.Users.CountAsync(spec, cancellationToken);
        var allStudents = await _unitOfWork.Users.GetAllAsync(spec, cancellationToken);

        // Manual pagination
        var pagedStudents = allStudents
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize);

        var studentDtos = pagedStudents.Select(student => new StudentSummaryDto
        {
            UserId = student.Id,
            Email = student.Email.Value,
            UserName = student.UserName.Value,
            FullName = student.StudentProfile?.FullName ?? string.Empty,
            DateOfBirth = student.StudentProfile?.DateOfBirth ?? default,
            Age = student.StudentProfile?.GetAge() ?? 0,
            Major = student.StudentProfile?.Major,
            IsProfileComplete = student.StudentProfile?.IsProfileComplete() ?? false,
            HasMajor = student.StudentProfile?.HasMajor() ?? false,
            IsAdult = student.StudentProfile?.IsAdult() ?? false,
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
/// Handler for GetStudentsByAgeRangeQuery
/// </summary>
public class GetStudentsByAgeRangeQueryHandler
    : IRequestHandler<GetStudentsByAgeRangeQuery, GetAllStudentsResponse>
{
    private readonly IIdentityUnitOfWork _unitOfWork;

    public GetStudentsByAgeRangeQueryHandler(IIdentityUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<GetAllStudentsResponse> Handle(
        GetStudentsByAgeRangeQuery request,
        CancellationToken cancellationToken
    )
    {
        var spec = new StudentsByAgeRangeSpecification(request.MinAge, request.MaxAge);

        var totalCount = await _unitOfWork.Users.CountAsync(spec, cancellationToken);
        var allStudents = await _unitOfWork.Users.GetAllAsync(spec, cancellationToken);

        // Manual pagination
        var pagedStudents = allStudents
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize);

        var studentDtos = pagedStudents.Select(student => new StudentSummaryDto
        {
            UserId = student.Id,
            Email = student.Email.Value,
            UserName = student.UserName.Value,
            FullName = student.StudentProfile?.FullName ?? string.Empty,
            DateOfBirth = student.StudentProfile?.DateOfBirth ?? default,
            Age = student.StudentProfile?.GetAge() ?? 0,
            Major = student.StudentProfile?.Major,
            IsProfileComplete = student.StudentProfile?.IsProfileComplete() ?? false,
            HasMajor = student.StudentProfile?.HasMajor() ?? false,
            IsAdult = student.StudentProfile?.IsAdult() ?? false,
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
