using Ardalis.Specification;
using Identity.Domain.Entities;
using Identity.Domain.Enums;

namespace Identity.Application.Specifications.Students;

/// <summary>
/// Specification to get students who don't have a major assigned
/// Replaces IStudentRepository.GetStudentsWithoutMajorAsync method
/// </summary>
public class GetStudentsWithoutMajorSpec : Specification<Student>
{
    public GetStudentsWithoutMajorSpec()
    {
        Query.Where(s => string.IsNullOrWhiteSpace(s.Major) && s.Status == UserStatus.Active);
    }
}
