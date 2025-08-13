using Ardalis.Specification;
using Identity.Domain.Entities;
using Identity.Domain.Enums;

namespace Identity.Application.Specifications.Teachers;

/// <summary>
/// Specification to get teachers who don't have a specialization assigned
/// Replaces ITeacherRepository.GetTeachersWithoutSpecializationAsync method
/// </summary>
public class GetTeachersWithoutSpecializationSpec : Specification<Teacher>
{
    public GetTeachersWithoutSpecializationSpec()
    {
        Query.Where(t =>
            string.IsNullOrWhiteSpace(t.Specialization) && t.Status == UserStatus.Active
        );
    }
}
