using Ardalis.Specification;
using Identity.Domain.Entities;
using Identity.Domain.Enums;

namespace Identity.Application.Specifications.Students;

/// <summary>
/// Specification to get students by major
/// Replaces IStudentRepository.GetByMajorAsync method
/// </summary>
public class GetStudentsByMajorSpec : Specification<Student>
{
    public GetStudentsByMajorSpec(string major)
    {
        Query.Where(s => s.Major == major && s.Status == UserStatus.Active);
    }
}
