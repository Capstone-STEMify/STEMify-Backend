using Ardalis.Specification;
using Classroom.Domain.Entities;

namespace Classroom.Application.Specifications.ClassroomResources
{
    public class ClassroomResourceByClassroomIdSpecification : Specification<ClassroomResource>
    {
        //public ClassroomResourceByClassroomIdSpecification(ClassroomResourceParams classroomResourceParams)
        //{
        //    // Apply filter
        //    if (!string.IsNullOrEmpty(classroomResourceParams.Search))
        //    {
        //        Query.Where(c => c.Course.Title.ToLower().Contains(classroomResourceParams.Search));
        //    }

        //    if (classroomResourceParams.ClassroomId.HasValue)
        //    {
        //        Query.Where(c => c.ClassroomId == classroomResourceParams.ClassroomId);
        //    }

        //    // apply order
        //    if (!string.IsNullOrEmpty(classroomResourceParams.SortOrder))
        //    {
        //        switch (classroomResourceParams.SortOrder.ToLower())
        //        {
        //            case "coursenameasc":
        //                Query.OrderBy(c => c.Course.Title);
        //                break;
        //            case "coursenamedesc":
        //                Query.OrderByDescending(c => c.Course.Title);
        //                break;
        //            default:
        //                Query.OrderBy(c => c.Course.Title);
        //                break;
        //        }
        //    }
        //    else
        //    {
        //        Query.OrderByDescending(c => c.Course.Title);
        //    }

        //    Query.Include(cr => cr.Course);

        //    // Apply pagination
        //    Query
        //        .Skip((classroomResourceParams.PageNumber - 1) * classroomResourceParams.PageSize)
        //        .Take(classroomResourceParams.PageSize);
        //}
    }

    public class ClassroomResourceByIdSpecification : Specification<ClassroomResource>
    {
        public ClassroomResourceByIdSpecification(int id)
        {
            Query.Where(cr => cr.Id == id);
        }
    }
}
