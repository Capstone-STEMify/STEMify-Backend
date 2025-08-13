using Ardalis.Specification;
using Identity.Domain.Entities;
using Identity.Domain.Enums;

namespace Identity.Application.Specifications.Students;

/// <summary>
/// Specification to get active students
/// Replaces IStudentRepository.GetActiveStudentsAsync method
/// </summary>
public class GetActiveStudentsSpec : Specification<Student>
{
    public GetActiveStudentsSpec()
    {
        Query.Where(s => s.Status == UserStatus.Active);
    }
}
