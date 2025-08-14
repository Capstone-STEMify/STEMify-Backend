using Identity.Application.Common.Interfaces.Repositories;
using Identity.Application.Common.Models;
using Identity.Application.Common.Models.Users;
using MediatR;

namespace Identity.Application.Users.Queries.GetTeachersBySpecialization;

/// <summary>
/// Handler for GetTeachersBySpecializationQuery
/// </summary>
public class GetTeachersBySpecializationQueryHandler
    : IRequestHandler<GetTeachersBySpecializationQuery, PagedResult<TeacherSummaryDto>>
{
    private readonly ITeacherRepository _teacherRepository;

    public GetTeachersBySpecializationQueryHandler(ITeacherRepository teacherRepository)
    {
        _teacherRepository = teacherRepository;
    }

    public async Task<PagedResult<TeacherSummaryDto>> Handle(
        GetTeachersBySpecializationQuery request,
        CancellationToken cancellationToken
    )
    {
        // Get all teachers using new Application repository interface
        var allTeachers = await _teacherRepository.GetAllAsync();

        // Filter by specialization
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

        var totalCount = filteredTeachers.Count();

        // Apply pagination
        var pagedTeachers = filteredTeachers
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize);

        var teacherDtos = pagedTeachers.Select(teacher => new TeacherSummaryDto
        {
            Id = teacher.Id,
            Email = teacher.Email ?? string.Empty,
            UserName = teacher.UserName ?? string.Empty,
            FullName = teacher.FullName,
            FirstName = teacher.FirstName,
            LastName = teacher.LastName,
            Status = teacher.Status.ToString(),
            CreatedAt = teacher.CreatedAt,
            LastLoginAt = teacher.LastLoginAt,
            Bio = teacher.Bio,
            Specialization = teacher.Specialization,
            IsProfileComplete = teacher.IsProfileComplete(),
        });

        return new PagedResult<TeacherSummaryDto>(
            teacherDtos,
            totalCount,
            request.Page,
            request.PageSize
        );
    }
}
