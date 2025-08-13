using Ardalis.Specification;
using Identity.Domain.Entities;
using Identity.Domain.Enums;

namespace Identity.Application.Specifications.Students;

/// <summary>
/// Specification to count students by major
/// Replaces IStudentRepository.CountByMajorAsync method
/// </summary>
public class CountStudentsByMajorSpec : Specification<Student>
{
    public CountStudentsByMajorSpec(string major)
    {
        Query.Where(s => s.Major == major && s.Status == UserStatus.Active);
    }
}
