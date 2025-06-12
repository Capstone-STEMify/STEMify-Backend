//using Infrastructure.Common;

//namespace Classroom.Application.Specifications.Classrooms
//{
//    public class ClassroomSpecification : BaseSpecification<Domain.Entities.Classroom>
//    {
//        public ClassroomSpecification(ClassroomParams classroomParams)
//            : base(x => (string.IsNullOrEmpty(classroomParams.Search) || x.Name.ToLower().Contains(classroomParams.Search)) &&
//                         (!classroomParams.TeacherId.HasValue || x.TeacherId == classroomParams.TeacherId) &&
//                         (string.IsNullOrEmpty(classroomParams.ClassCode) || x.ClassCode == classroomParams.ClassCode) &&
//                         (!classroomParams.Status.HasValue || x.Status == classroomParams.Status))
//        {
//            ApplyPaging(classroomParams.PageSize * (classroomParams.PageNumber - 1), classroomParams.PageSize);

//            if (!string.IsNullOrEmpty(classroomParams.OrderBy))
//            {
//                switch (classroomParams.OrderBy.ToLower())
//                {
//                    case "name":
//                        AddOrderBy(x => x.Name);
//                        break;
//                    case "dateAsc":
//                        AddOrderBy(x => x.CreatedAt);
//                        break;
//                    case "dateDesc":
//                        AddOrderByDescending(x => x.CreatedAt);
//                        break;
//                    default:
//                        AddOrderByDescending(x => x.CreatedAt);
//                        break;
//                }
//            }
//            else
//            {
//                AddOrderByDescending(x => x.CreatedAt);
//            }
//        }

//        public ClassroomSpecification(int id) : base(x => x.Id == id)
//        {
//            AddInclude(x => x.Enrollments);
//            AddInclude(x => x.Resources);
//            AddInclude(x => x.Annoucements);
//        }
//    }
//}