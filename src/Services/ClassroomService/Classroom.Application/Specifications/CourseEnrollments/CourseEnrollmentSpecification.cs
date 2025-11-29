using Ardalis.Specification;
using Classroom.Domain.Entities;
using Classroom.Domain.Enums;

namespace Classroom.Application.Specifications.CourseEnrollments
{
    public class GetLatestActiveCourseEnrollmentSpecification : Specification<CourseEnrollment>
    {
        public GetLatestActiveCourseEnrollmentSpecification(
            Guid studentId, int courseId, int? curriculumEnrollmentId = null, int? classroomId = null)
        {
            Query
                .Where(e => e.StudentId == studentId
                         && e.CourseId == courseId
                         && (curriculumEnrollmentId.HasValue ? e.CurriculumEnrollmentId == curriculumEnrollmentId : e.CurriculumEnrollmentId == null)
                         // TODO: re-enable classroom filtering when courseEnrollment has ClassroomId
                         //&& (classroomId.HasValue ? e.ClassroomId == classroomId : e.ClassroomId == null)
                         && e.Status != EnrollmentStatus.Unenrolled)
                .OrderByDescending(e => e.EnrolledAt);
        }
    }

    public class GetCourseEnrollmentByIdSpecification : Specification<CourseEnrollment>
    {
        public GetCourseEnrollmentByIdSpecification(int enrollmentId)
        {
            Query
                .Where(e => e.Id == enrollmentId);
        }
    }
    public class GetStudentCourseProgressByClassroomIdSpecification : Specification<CourseEnrollment>
    {
        public GetStudentCourseProgressByClassroomIdSpecification(int classroomId, int courseId)
        {
            Query
            .Where(ce => ce.CourseId == courseId &&
                         ce.CurriculumEnrollment != null &&
                         ce.CurriculumEnrollment.ClassroomId == classroomId)
            .Include(ce => ce.CurriculumEnrollment!)
            .Include(ce => ce.LessonProgress)
                .ThenInclude(lp => lp.SectionProgress);
        }
    }
}
