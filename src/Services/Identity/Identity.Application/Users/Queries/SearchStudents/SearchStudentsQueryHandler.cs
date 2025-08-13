using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Models;
using Identity.Application.Common.Models.Users;
using MediatR;

namespace Identity.Application.Users.Queries.SearchStudents;

/// <summary>
/// Handler for SearchStudentsQuery
/// </summary>
public class SearchStudentsQueryHandler(IIdentityUnitOfWork unitOfWork)
    : IRequestHandler<SearchStudentsQuery, PagedResult<StudentSummaryDto>>
{
    public async Task<PagedResult<StudentSummaryDto>> Handle(
        SearchStudentsQuery request,
        CancellationToken cancellationToken
    )
    {
        // Get all students using TPT-aware repository
        var allStudents = await unitOfWork.Users.GetStudentsAsync();

        // Apply filters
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
                s.FirstName.Contains(request.SearchTerm, StringComparison.OrdinalIgnoreCase)
                || s.LastName.Contains(request.SearchTerm, StringComparison.OrdinalIgnoreCase)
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

        // Apply pagination
        var pagedStudents = filteredStudents
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize);

        var studentDtos = pagedStudents.Select(student => new StudentSummaryDto
        {
            Id = student.Id,
            Email = student.Email ?? string.Empty,
            UserName = student.UserName ?? string.Empty,
            FullName = student.FullName,
            FirstName = student.FirstName,
            LastName = student.LastName,
            Status = student.Status.ToString(),
            CreatedAt = student.CreatedAt,
            LastLoginAt = student.LastLoginAt,
            Bio = student.Bio,
            Major = student.Major,
            DateOfBirth = student.DateOfBirth,
            Age = student.GetAge(),
            IsAdult = student.IsAdult(),
            IsProfileComplete = student.IsProfileComplete(),
        });

        return new PagedResult<StudentSummaryDto>(
            studentDtos,
            totalCount,
            request.Page,
            request.PageSize
        );
    }
}
