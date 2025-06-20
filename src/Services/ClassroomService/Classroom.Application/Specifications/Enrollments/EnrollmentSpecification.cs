using Ardalis.Specification;
using Classroom.Domain.Entities;

namespace Classroom.Application.Specifications.Enrollments
{
    public class EnrollmentsByStudentSpecification : Specification<Enrollment>
    {
        public EnrollmentsByStudentSpecification(EnrollmentParams enrollmentParams)
        {
            // Apply filter
            if (!string.IsNullOrEmpty(enrollmentParams.Search))
            {
                Query.Where(c => c.Classroom.Name.ToLower().Contains(enrollmentParams.Search));
            }

            if (enrollmentParams.StudentId.HasValue)
            {
                Query.Where(c => c.StudentId == enrollmentParams.StudentId);
            }

            if (enrollmentParams.Status.HasValue)
            {
                Query.Where(c => c.Status == enrollmentParams.Status);
            }

            // apply order
            if (!string.IsNullOrEmpty(enrollmentParams.SortOrder))
            {
                switch (enrollmentParams.SortOrder.ToLower())
                {
                    case "classroomnameasc":
                        Query.OrderBy(c => c.Classroom.Name);
                        break;
                    case "classroomnamedesc":
                        Query.OrderByDescending(c => c.Classroom.Name);
                        break;
                    case "enrolleddateasc":
                        Query.OrderBy(c => c.EnrolledAt);
                        break;
                    case "enrolleddatedesc":
                        Query.OrderByDescending(c => c.EnrolledAt);
                        break;
                    default:
                        Query.OrderByDescending(c => c.EnrolledAt);
                        break;
                }
            }
            else
            {
                Query.OrderByDescending(c => c.EnrolledAt);
            }

            // Include related entities
            Query.Include(c => c.Classroom);

            // Apply pagination
            Query
                .Skip((enrollmentParams.PageNumber - 1) * enrollmentParams.PageSize)
                .Take(enrollmentParams.PageSize);
        }
    }

    public class EnrollmentByIdSpecification : Specification<Enrollment>
    {
        public EnrollmentByIdSpecification(int id)
        {
            Query.Where(e => e.Id == id);
            Query.Include(e => e.Classroom);
        }
    }
}
