using Ardalis.Specification;
using Identity.Domain.Entities;
using Identity.Domain.Enums;

namespace Identity.Application.Specifications.Students;

/// <summary>
/// Specification to count students by age range
/// Replaces IStudentRepository.CountByAgeRangeAsync method
/// </summary>
public class CountStudentsByAgeRangeSpec : Specification<Student>
{
    public CountStudentsByAgeRangeSpec(int minAge, int maxAge)
    {
        var today = DateTime.Today;
        var maxBirthDate = today.AddYears(-minAge);
        var minBirthDate = today.AddYears(-maxAge - 1);

        Query.Where(s => s.DateOfBirth >= minBirthDate &&
                        s.DateOfBirth <= maxBirthDate &&
                        s.Status == UserStatus.Active);
    }
}
