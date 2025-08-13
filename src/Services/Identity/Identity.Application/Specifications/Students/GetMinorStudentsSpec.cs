using Ardalis.Specification;
using Identity.Domain.Entities;
using Identity.Domain.Enums;

namespace Identity.Application.Specifications.Students;

/// <summary>
/// Specification to get minor students (under 18 years old)
/// Replaces IStudentRepository.GetMinorStudentsAsync method
/// </summary>
public class GetMinorStudentsSpec : Specification<Student>
{
    public GetMinorStudentsSpec()
    {
        var adultBirthDate = DateTime.Today.AddYears(-18);

        Query.Where(s => s.DateOfBirth > adultBirthDate && s.Status == UserStatus.Active);
    }
}
