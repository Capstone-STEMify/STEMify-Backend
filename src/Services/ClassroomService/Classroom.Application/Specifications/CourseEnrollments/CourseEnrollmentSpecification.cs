using Ardalis.Specification;
using Classroom.Domain.Entities;
using Classroom.Domain.Enums;

namespace Classroom.Application.Specifications.CourseEnrollments
{
    public class GetLatestActiveCourseEnrollmentSpecification : Specification<CourseEnrollment>
    {
        public GetLatestActiveCourseEnrollmentSpecification(Guid studentId, int courseId, int? curriculumEnrollmentId = null)
        {
            Query
                .Where(e => e.StudentId == studentId
                         && e.CourseId == courseId
                         && (curriculumEnrollmentId.HasValue ? e.CurriculumEnrollmentId == curriculumEnrollmentId : e.CurriculumEnrollmentId == null)
                         && e.Status != EnrollmentStatus.Dropped && e.Status != EnrollmentStatus.Failed)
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
}
