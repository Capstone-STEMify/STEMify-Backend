using Ardalis.Specification;
using Identity.Domain.Entities;
using Identity.Domain.Enums;

namespace Identity.Application.Specifications.Teachers;

/// <summary>
/// Specification to count teachers by specialization
/// Replaces ITeacherRepository.CountBySpecializationAsync method
/// </summary>
public class CountTeachersBySpecializationSpec : Specification<Teacher>
{
    public CountTeachersBySpecializationSpec(string specialization)
    {
        Query.Where(t => t.Specialization == specialization && t.Status == UserStatus.Active);
    }
}
