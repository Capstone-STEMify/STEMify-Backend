using Ardalis.Specification;
using Identity.Domain.Entities;
using Identity.Domain.Enums;

namespace Identity.Application.Specifications.Teachers;

/// <summary>
/// General-purpose Teacher specification with filtering, sorting, and paging
/// Follows Classroom service pattern for comprehensive query support
/// </summary>
public class TeacherSpecification : Specification<Teacher>
{
    public TeacherSpecification(TeacherParams teacherParams)
    {
        // Apply filters
        if (!string.IsNullOrEmpty(teacherParams.Search))
        {
            Query.Where(t => t.FirstName.Contains(teacherParams.Search) ||
                           t.LastName.Contains(teacherParams.Search) ||
                           t.Email!.Contains(teacherParams.Search) ||
                           (t.Specialization != null && t.Specialization.Contains(teacherParams.Search)));
        }

        if (!string.IsNullOrEmpty(teacherParams.Specialization))
        {
            Query.Where(t => t.Specialization == teacherParams.Specialization);
        }

        if (teacherParams.HasSpecialization.HasValue)
        {
            if (teacherParams.HasSpecialization.Value)
                Query.Where(t => !string.IsNullOrWhiteSpace(t.Specialization));
            else
                Query.Where(t => string.IsNullOrWhiteSpace(t.Specialization));
        }

        if (teacherParams.IsActive.HasValue)
        {
            if (teacherParams.IsActive.Value)
                Query.Where(t => t.Status == UserStatus.Active);
            else
                Query.Where(t => t.Status != UserStatus.Active);
        }
        else
        {
            // Default to active teachers only
            Query.Where(t => t.Status == UserStatus.Active);
        }

        // Apply sorting
        if (!string.IsNullOrEmpty(teacherParams.SortOrder))
        {
            switch (teacherParams.SortOrder.ToLower())
            {
                case "firstnameasc":
                    Query.OrderBy(t => t.FirstName);
                    break;
                case "firstnamedesc":
                    Query.OrderByDescending(t => t.FirstName);
                    break;
                case "lastnameasc":
                    Query.OrderBy(t => t.LastName);
                    break;
                case "lastnamedesc":
                    Query.OrderByDescending(t => t.LastName);
                    break;
                case "emailasc":
                    Query.OrderBy(t => t.Email);
                    break;
                case "emaildesc":
                    Query.OrderByDescending(t => t.Email);
                    break;
                case "specializationasc":
                    Query.OrderBy(t => t.Specialization);
                    break;
                case "specializationdesc":
                    Query.OrderByDescending(t => t.Specialization);
                    break;
                case "createddateasc":
                    Query.OrderBy(t => t.CreatedAt);
                    break;
                case "createddatedesc":
                    Query.OrderByDescending(t => t.CreatedAt);
                    break;
                default:
                    Query.OrderByDescending(t => t.CreatedAt);
                    break;
            }
        }
        else
        {
            Query.OrderByDescending(t => t.CreatedAt);
        }

        // Apply pagination
        Query
            .Skip((teacherParams.PageNumber - 1) * teacherParams.PageSize)
            .Take(teacherParams.PageSize);
    }
}

/// <summary>
/// Specification to get a teacher by ID
/// </summary>
public class TeacherByIdSpec : Specification<Teacher>
{
    public TeacherByIdSpec(Guid id)
    {
        Query.Where(t => t.Id == id && t.Status != UserStatus.Deleted);
    }
}
