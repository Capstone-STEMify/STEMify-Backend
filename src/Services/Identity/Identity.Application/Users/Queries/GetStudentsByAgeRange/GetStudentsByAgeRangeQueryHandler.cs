using Identity.Application.Common.Interfaces;
using Identity.Application.Common.Models;
using Identity.Application.Common.Models.Users;
using MediatR;

namespace Identity.Application.Users.Queries.GetStudentsByAgeRange;

/// <summary>
/// Handler for GetStudentsByAgeRangeQuery
/// </summary>
public class GetStudentsByAgeRangeQueryHandler : IRequestHandler<GetStudentsByAgeRangeQuery, PagedResult<StudentSummaryDto>>
{
    private readonly IIdentityUnitOfWork _unitOfWork;

    public GetStudentsByAgeRangeQueryHandler(IIdentityUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PagedResult<StudentSummaryDto>> Handle(
        GetStudentsByAgeRangeQuery request,
        CancellationToken cancellationToken)
    {
        // Validate age range
        if (request.MinAge < 0 || request.MaxAge < 0 || request.MinAge > request.MaxAge)
        {
            throw new ArgumentException("Invalid age range");
        }

        // Get students by age range with pagination
        var students = await _unitOfWork.Students.GetByAgeRangeAsync(
            request.MinAge,
            request.MaxAge,
            request.Page,
            request.PageSize,
            cancellationToken);

        var totalCount = await _unitOfWork.Students.CountByAgeRangeAsync(
            request.MinAge,
            request.MaxAge,
            cancellationToken);

        var studentDtos = students.Select(student => new StudentSummaryDto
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
            IsProfileComplete = student.IsProfileComplete()
        });

        return new PagedResult<StudentSummaryDto>(studentDtos, totalCount, request.Page, request.PageSize);
    }
}