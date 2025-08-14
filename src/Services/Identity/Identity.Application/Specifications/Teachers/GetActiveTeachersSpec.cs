using Ardalis.Specification;
using Identity.Domain.Entities;
using Identity.Domain.Enums;

namespace Identity.Application.Specifications.Teachers;

/// <summary>
/// Specification to get active teachers
/// Replaces ITeacherRepository.GetActiveTeachersAsync method
/// </summary>
public class GetActiveTeachersSpec : Specification<Teacher>
{
    public GetActiveTeachersSpec()
    {
        Query.Where(t => t.Status == UserStatus.Active);
    }
}
