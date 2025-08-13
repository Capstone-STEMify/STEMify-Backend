using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Interfaces.Repositories;
using MediatR;

namespace Identity.Application.Users.Queries.GetAllTeachers;

/// <summary>
/// Handler for GetAllTeachersQuery - Updated for TPT pattern
/// </summary>
public class GetAllTeachersQueryHandler
    : IRequestHandler<GetAllTeachersQuery, GetAllTeachersResponse>
{
    private readonly ITeacherRepository _teacherRepository;

    public GetAllTeachersQueryHandler(ITeacherRepository teacherRepository)
    {
        _teacherRepository = teacherRepository;
    }

    public async Task<GetAllTeachersResponse> Handle(
        GetAllTeachersQuery request,
        CancellationToken cancellationToken
    )
    {
        // Get all teachers using new Application repository interface
        var allTeachers = await _teacherRepository.GetAllAsync();

        // Apply filters based on request parameters
        var filteredTeachers = allTeachers.AsEnumerable();

        if (request.IsProfileComplete.HasValue)
        {
            filteredTeachers = filteredTeachers.Where(t =>
                t.IsProfileComplete() == request.IsProfileComplete.Value
            );
        }

        if (request.HasSpecialization.HasValue)
        {
            filteredTeachers = filteredTeachers.Where(t =>
                t.HasSpecialization() == request.HasSpecialization.Value
            );
        }

        var totalCount = filteredTeachers.Count();

        // Manual pagination
        var pagedTeachers = filteredTeachers
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize);

        var teacherDtos = pagedTeachers.Select(teacher => new TeacherSummaryDto
        {
            UserId = teacher.Id,
            Email = teacher.Email ?? string.Empty,
            UserName = teacher.UserName ?? string.Empty,
            FullName = teacher.FullName,
            Specialization = teacher.Specialization,
            IsProfileComplete = teacher.IsProfileComplete(),
            HasSpecialization = teacher.HasSpecialization(),
            CreatedAt = teacher.CreatedAt,
            LastLoginAt = teacher.LastLoginAt,
        });

        return new GetAllTeachersResponse(
            teacherDtos,
            request.PageNumber,
            request.PageSize,
            totalCount
        );
    }
}

/// <summary>
/// Handler for SearchTeachersQuery - Updated for TPT pattern
/// </summary>
public class SearchTeachersQueryHandler
    : IRequestHandler<SearchTeachersQuery, GetAllTeachersResponse>
{
    private readonly ITeacherRepository _teacherRepository;

    public SearchTeachersQueryHandler(ITeacherRepository teacherRepository)
    {
        _teacherRepository = teacherRepository;
    }

    public async Task<GetAllTeachersResponse> Handle(
        SearchTeachersQuery request,
        CancellationToken cancellationToken
    )
    {
        // Get all teachers using new Application repository interface
        var allTeachers = await _teacherRepository.GetAllAsync();

        // Apply search filters
        var filteredTeachers = allTeachers.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(request.Specialization))
        {
            filteredTeachers = filteredTeachers.Where(t =>
                t.Specialization != null
                && t.Specialization.Contains(
                    request.Specialization,
                    StringComparison.OrdinalIgnoreCase
                )
            );
        }

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            filteredTeachers = filteredTeachers.Where(t =>
                t.FullName.Contains(request.SearchTerm, StringComparison.OrdinalIgnoreCase)
                || (
                    t.Email != null
                    && t.Email.Contains(request.SearchTerm, StringComparison.OrdinalIgnoreCase)
                )
                || (
                    t.UserName != null
                    && t.UserName.Contains(request.SearchTerm, StringComparison.OrdinalIgnoreCase)
                )
            );
        }

        var totalCount = filteredTeachers.Count();

        // Manual pagination
        var pagedTeachers = filteredTeachers
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize);

        var teacherDtos = pagedTeachers.Select(teacher => new TeacherSummaryDto
        {
            UserId = teacher.Id,
            Email = teacher.Email ?? string.Empty,
            UserName = teacher.UserName ?? string.Empty,
            FullName = teacher.FullName,
            Specialization = teacher.Specialization,
            IsProfileComplete = teacher.IsProfileComplete(),
            HasSpecialization = teacher.HasSpecialization(),
            CreatedAt = teacher.CreatedAt,
            LastLoginAt = teacher.LastLoginAt,
        });

        return new GetAllTeachersResponse(
            teacherDtos,
            request.PageNumber,
            request.PageSize,
            totalCount
        );
    }
}
