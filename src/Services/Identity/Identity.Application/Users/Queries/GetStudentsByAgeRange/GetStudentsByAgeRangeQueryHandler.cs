using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Models;
using Identity.Application.Common.Models.Users;
using MediatR;

namespace Identity.Application.Users.Queries.GetStudentsByAgeRange;

/// <summary>
/// Handler for GetStudentsByAgeRangeQuery
/// </summary>
public class GetStudentsByAgeRangeQueryHandler(IIdentityUnitOfWork unitOfWork)
    : IRequestHandler<GetStudentsByAgeRangeQuery, PagedResult<StudentSummaryDto>>
{
    public async Task<PagedResult<StudentSummaryDto>> Handle(
        GetStudentsByAgeRangeQuery request,
        CancellationToken cancellationToken
    )
    {
        // Get all students using TPT-aware repository
        var allStudents = await unitOfWork.Users.GetStudentsAsync();

        // Apply age range filter
        var filteredStudents = allStudents.Where(s =>
        {
            var age = s.GetAge();
            return age >= request.MinAge && age <= request.MaxAge;
        });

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
