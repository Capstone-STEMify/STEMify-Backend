using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Models;
using Identity.Application.Common.Models.Users;
using MediatR;

namespace Identity.Application.Users.Queries.GetTeachersBySpecialization;

/// <summary>
/// Handler for GetTeachersBySpecializationQuery
/// </summary>
public class GetTeachersBySpecializationQueryHandler : IRequestHandler<GetTeachersBySpecializationQuery, PagedResult<TeacherSummaryDto>>
{
    private readonly IIdentityUnitOfWork _unitOfWork;

    public GetTeachersBySpecializationQueryHandler(IIdentityUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PagedResult<TeacherSummaryDto>> Handle(
        GetTeachersBySpecializationQuery request,
        CancellationToken cancellationToken)
    {
        // Get all teachers using TPT-aware repository
        var allTeachers = await _unitOfWork.Users.GetTeachersAsync();

        // Filter by specialization
        var filteredTeachers = allTeachers.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(request.Specialization))
        {
            filteredTeachers = filteredTeachers.Where(t =>
                t.Specialization != null &&
                t.Specialization.Contains(request.Specialization, StringComparison.OrdinalIgnoreCase));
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
            IsProfileComplete = teacher.IsProfileComplete()
        });

        return new PagedResult<TeacherSummaryDto>(teacherDtos, totalCount, request.Page, request.PageSize);
    }
}