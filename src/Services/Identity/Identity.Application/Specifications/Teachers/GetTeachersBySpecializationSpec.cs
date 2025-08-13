using Ardalis.Specification;
using Identity.Domain.Entities;
using Identity.Domain.Enums;

namespace Identity.Application.Specifications.Teachers;

/// <summary>
/// Specification to get teachers by specialization
/// Replaces ITeacherRepository.GetBySpecializationAsync method
/// </summary>
public class GetTeachersBySpecializationSpec : Specification<Teacher>
{
    public GetTeachersBySpecializationSpec(string specialization)
    {
        Query.Where(t => t.Specialization == specialization && t.Status == UserStatus.Active);
    }
}
