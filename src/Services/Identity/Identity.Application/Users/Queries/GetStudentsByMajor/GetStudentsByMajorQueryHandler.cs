using Identity.Application.Common.Models;
using Identity.Application.Common.Models.Users;
using Identity.Application.Common.Interfaces;
using MediatR;

namespace Identity.Application.Users.Queries.GetStudentsByMajor;

/// <summary>
/// Handler for GetStudentsByMajorQuery
/// </summary>
public class GetStudentsByMajorQueryHandler : IRequestHandler<GetStudentsByMajorQuery, PagedResult<StudentSummaryDto>>
{
    private readonly IIdentityUnitOfWork _unitOfWork;

    public GetStudentsByMajorQueryHandler(IIdentityUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PagedResult<StudentSummaryDto>> Handle(
        GetStudentsByMajorQuery request,
        CancellationToken cancellationToken)
    {
        // Get all students using TPT-aware repository
        var allStudents = await _unitOfWork.Users.GetStudentsAsync();

        // Filter by major
        var filteredStudents = allStudents.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(request.Major))
        {
            filteredStudents = filteredStudents.Where(s =>
                s.Major != null &&
                s.Major.Contains(request.Major, StringComparison.OrdinalIgnoreCase));
        }

        var totalCount = filteredStudents.Count();

        // Apply pagination
        var students = filteredStudents
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize);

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