using Ardalis.Specification;
using Identity.Domain.Entities;
using Identity.Domain.Enums;

namespace Identity.Application.Specifications.Teachers;

/// <summary>
/// Specification to get teachers who have a specialization assigned
/// Replaces ITeacherRepository.GetTeachersWithSpecializationAsync method
/// </summary>
public class GetTeachersWithSpecializationSpec : Specification<Teacher>
{
    public GetTeachersWithSpecializationSpec()
    {
        Query.Where(t =>
            !string.IsNullOrWhiteSpace(t.Specialization) && t.Status == UserStatus.Active
        );
    }
}
