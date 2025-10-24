using Ardalis.Specification;
using Classroom.Domain.Entities;
using Classroom.Domain.Enums;

namespace Classroom.Application.Specifications.StudentProgress
{
    public class StudentCompletedLessonProgressByEnrollmentSpec : Specification<StudentLessonProgress>
    {
        public StudentCompletedLessonProgressByEnrollmentSpec(int enrollmentId)
        {
            Query.Where(lp => lp.EnrollmentId == enrollmentId && lp.Status == ProgressStatus.Completed);
        }
    }
}
