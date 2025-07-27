using Ardalis.Specification;
using Identity.Domain.Entities;
using Identity.Domain.Enums;

namespace Identity.Application.Specifications.Students;

/// <summary>
/// Specification to get adult students (18+ years old)
/// Replaces IStudentRepository.GetAdultStudentsAsync method
/// </summary>
public class GetAdultStudentsSpec : Specification<Student>
{
    public GetAdultStudentsSpec()
    {
        var adultBirthDate = DateTime.Today.AddYears(-18);

        Query.Where(s => s.DateOfBirth <= adultBirthDate && s.Status == UserStatus.Active);
    }
}
