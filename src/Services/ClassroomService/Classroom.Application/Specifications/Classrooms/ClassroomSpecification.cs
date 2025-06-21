using Ardalis.Specification;
using Classroom.Domain.Enums;

namespace Classroom.Application.Specifications.Classrooms
{
    public class ClassroomSpecification : Specification<Domain.Entities.Classroom>
    {
        public ClassroomSpecification(ClassroomParams classroomParams)
        {
            // Apply filter
            if (!string.IsNullOrEmpty(classroomParams.Search))
                Query.Where(c => c.Name.Contains(classroomParams.Search));

            if (classroomParams.Status.HasValue)
                Query.Where(c => c.Status == classroomParams.Status);
            else
                Query.Where(c => c.Status == ClassroomStatus.Active);

            if (classroomParams.TeacherId.HasValue)
                Query.Where(c => c.TeacherId == classroomParams.TeacherId);

            if (classroomParams.CourseId.HasValue)
                Query.Where(c => c.Resources.Any(e => e.ResourceId == classroomParams.CourseId));

            // Apply sorting
            if (!string.IsNullOrEmpty(classroomParams.SortOrder))
            {
                switch (classroomParams.SortOrder.ToLower())
                {
                    case "nameasc":
                        Query.OrderBy(c => c.Name);
                        break;
                    case "namedesc":
                        Query.OrderByDescending(c => c.Name);
                        break;
                    case "createddateasc":
                        Query.OrderBy(c => c.CreatedAt);
                        break;
                    case "createddatedesc":
                        Query.OrderByDescending(c => c.CreatedAt);
                        break;
                    default:
                        Query.OrderByDescending(c => c.CreatedAt);
                        break;
                }
            }

            // include related entities
            Query.Include(c => c.Enrollments).ThenInclude(e => e.Student);
            Query.Include(c => c.Resources);

            // Apply pagination
            Query
                .Skip((classroomParams.PageNumber - 1) * classroomParams.PageSize)
                .Take(classroomParams.PageSize);
        }
    }

    public class ClassroomByIdSpecification : Specification<Domain.Entities.Classroom>
    {
        public ClassroomByIdSpecification(int id)
        {
            Query
                .Where(c => c.Id == id && c.Status != ClassroomStatus.Deleted)
                .Include(c => c.Enrollments)
                .ThenInclude(e => e.Student)
                .Include(c => c.Annoucements)
                .Include(c => c.Resources);
        }
    }
}
