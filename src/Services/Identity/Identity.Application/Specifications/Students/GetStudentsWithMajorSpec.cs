using Ardalis.Specification;
using Identity.Domain.Entities;
using Identity.Domain.Enums;

namespace Identity.Application.Specifications.Students;

/// <summary>
/// Specification to get students who have a major assigned
/// Replaces IStudentRepository.GetStudentsWithMajorAsync method
/// </summary>
public class GetStudentsWithMajorSpec : Specification<Student>
{
    public GetStudentsWithMajorSpec()
    {
        Query.Where(s => !string.IsNullOrWhiteSpace(s.Major) && s.Status == UserStatus.Active);
    }
}
