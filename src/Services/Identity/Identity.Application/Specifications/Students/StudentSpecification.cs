using Ardalis.Specification;
using Identity.Domain.Entities;
using Identity.Domain.Enums;

namespace Identity.Application.Specifications.Students;

/// <summary>
/// General-purpose Student specification with filtering, sorting, and paging
/// Follows Classroom service pattern for comprehensive query support
/// </summary>
public class StudentSpecification : Specification<Student>
{
    public StudentSpecification(StudentParams studentParams)
    {
        // Apply filters
        if (!string.IsNullOrEmpty(studentParams.Search))
        {
            Query.Where(s => s.FirstName.Contains(studentParams.Search) ||
                           s.LastName.Contains(studentParams.Search) ||
                           s.Email!.Contains(studentParams.Search) ||
                           (s.Major != null && s.Major.Contains(studentParams.Search)));
        }

        if (!string.IsNullOrEmpty(studentParams.Major))
        {
            Query.Where(s => s.Major == studentParams.Major);
        }

        if (studentParams.MinAge.HasValue || studentParams.MaxAge.HasValue)
        {
            var today = DateTime.Today;

            if (studentParams.MinAge.HasValue)
            {
                var maxBirthDate = today.AddYears(-studentParams.MinAge.Value);
                Query.Where(s => s.DateOfBirth <= maxBirthDate);
            }

            if (studentParams.MaxAge.HasValue)
            {
                var minBirthDate = today.AddYears(-studentParams.MaxAge.Value - 1);
                Query.Where(s => s.DateOfBirth >= minBirthDate);
            }
        }

        if (studentParams.HasMajor.HasValue)
        {
            if (studentParams.HasMajor.Value)
                Query.Where(s => !string.IsNullOrWhiteSpace(s.Major));
            else
                Query.Where(s => string.IsNullOrWhiteSpace(s.Major));
        }

        if (studentParams.IsAdult.HasValue)
        {
            var adultBirthDate = DateTime.Today.AddYears(-18);
            if (studentParams.IsAdult.Value)
                Query.Where(s => s.DateOfBirth <= adultBirthDate);
            else
                Query.Where(s => s.DateOfBirth > adultBirthDate);
        }

        if (studentParams.IsActive.HasValue)
        {
            if (studentParams.IsActive.Value)
                Query.Where(s => s.Status == UserStatus.Active);
            else
                Query.Where(s => s.Status != UserStatus.Active);
        }
        else
        {
            // Default to active students only
            Query.Where(s => s.Status == UserStatus.Active);
        }

        // Apply sorting
        if (!string.IsNullOrEmpty(studentParams.SortOrder))
        {
            switch (studentParams.SortOrder.ToLower())
            {
                case "firstnameasc":
                    Query.OrderBy(s => s.FirstName);
                    break;
                case "firstnamedesc":
                    Query.OrderByDescending(s => s.FirstName);
                    break;
                case "lastnameasc":
                    Query.OrderBy(s => s.LastName);
                    break;
                case "lastnamedesc":
                    Query.OrderByDescending(s => s.LastName);
                    break;
                case "emailasc":
                    Query.OrderBy(s => s.Email);
                    break;
                case "emaildesc":
                    Query.OrderByDescending(s => s.Email);
                    break;
                case "majorasc":
                    Query.OrderBy(s => s.Major);
                    break;
                case "majordesc":
                    Query.OrderByDescending(s => s.Major);
                    break;
                case "ageasc":
                    Query.OrderByDescending(s => s.DateOfBirth); // Older birth date = younger age
                    break;
                case "agedesc":
                    Query.OrderBy(s => s.DateOfBirth); // Newer birth date = older age
                    break;
                case "createddateasc":
                    Query.OrderBy(s => s.CreatedAt);
                    break;
                case "createddatedesc":
                    Query.OrderByDescending(s => s.CreatedAt);
                    break;
                default:
                    Query.OrderByDescending(s => s.CreatedAt);
                    break;
            }
        }
        else
        {
            Query.OrderByDescending(s => s.CreatedAt);
        }

        // Apply pagination
        Query
            .Skip((studentParams.PageNumber - 1) * studentParams.PageSize)
            .Take(studentParams.PageSize);
    }
}

/// <summary>
/// Specification to get a student by ID
/// </summary>
public class StudentByIdSpec : Specification<Student>
{
    public StudentByIdSpec(Guid id)
    {
        Query.Where(s => s.Id == id && s.Status != UserStatus.Deleted);
    }
}
