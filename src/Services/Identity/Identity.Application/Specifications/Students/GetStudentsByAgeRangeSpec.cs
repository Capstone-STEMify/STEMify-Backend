using Ardalis.Specification;
using Identity.Domain.Entities;
using Identity.Domain.Enums;

namespace Identity.Application.Specifications.Students;

/// <summary>
/// Specification to get students by age range
/// Replaces IStudentRepository.GetByAgeRangeAsync method
/// </summary>
public class GetStudentsByAgeRangeSpec : Specification<Student>
{
    public GetStudentsByAgeRangeSpec(int minAge, int maxAge)
    {
        var today = DateTime.Today;
        var maxBirthDate = today.AddYears(-minAge);
        var minBirthDate = today.AddYears(-maxAge - 1);

        Query.Where(s => s.DateOfBirth >= minBirthDate &&
                        s.DateOfBirth <= maxBirthDate &&
                        s.Status == UserStatus.Active);
    }
}
