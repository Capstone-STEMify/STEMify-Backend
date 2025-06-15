using Ardalis.Specification;
using Classroom.Domain.Enums;

namespace Classroom.Application.Specifications.Classrooms
{
    public class ClassroomFilterSpecification : Specification<Domain.Entities.Classroom>
    {
        //    public ClassroomFilterSpecification(IPageRequest pageRequest, string? search = null, ClassroomStatus? status = null, Guid? teacherId = default)
        //    {
        //        // Apply filter
        //        if (!string.IsNullOrEmpty(search))
        //            Query.Where(c => c.Name.Contains(search));

        //        if (status.HasValue)
        //            Query.Where(c => c.Status == status);

        //        //if (teacherId.HasValue)
        //        //    Query.Where(c => c.TeacherId == teacherId);

        //        // Apply sorting
        //        if (!string.IsNullOrEmpty(pageRequest.SortOrder))
        //        {
        //            switch (pageRequest.SortOrder.ToLower())
        //            {
        //                case "nameasc":
        //                    Query.OrderBy(c => c.Name);
        //                    break;
        //                case "namedesc":
        //                    Query.OrderByDescending(c => c.Name);
        //                    break;
        //                case "createddateasc":
        //                    Query.OrderBy(c => c.CreatedAt);
        //                    break;
        //                case "createddatedesc":
        //                    Query.OrderByDescending(c => c.CreatedAt);
        //                    break;
        //                default:
        //                    Query.OrderByDescending(c => c.CreatedAt);
        //                    break;
        //            }
        //        }

        //        // Apply pagination
        //        Query.Skip((pageRequest.PageNumber - 1) * pageRequest.PageSize)
        //         .Take(pageRequest.PageSize);
        //    }
    }

    public class ClassroomByIdSpecification : Specification<Domain.Entities.Classroom>
    {
        public ClassroomByIdSpecification(int id)
        {
            Query.Where(c => c.Id == id && c.Status != ClassroomStatus.Deleted)
                .Include(c => c.Enrollments)
                .Include(c => c.Annoucements)
                .Include(c => c.Resources);
        }
    }
}