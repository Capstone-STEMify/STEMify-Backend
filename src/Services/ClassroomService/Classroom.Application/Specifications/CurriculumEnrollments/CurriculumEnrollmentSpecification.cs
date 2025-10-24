using Ardalis.Specification;
using Classroom.Domain.Entities;
using Classroom.Domain.Enums;

namespace Classroom.Application.Specifications.CurriculumEnrollments
{
    public class GetLatestActiveCurriculumEnrollmentSpecification : Specification<CurriculumEnrollment>
    {
        public GetLatestActiveCurriculumEnrollmentSpecification(Guid studentId, int curriculumId)
        {
            Query
                .Where(e => e.StudentId == studentId
                         && e.CurriculumId == curriculumId
                         && e.Status != EnrollmentStatus.Dropped && e.Status != EnrollmentStatus.Failed)
                .OrderByDescending(e => e.EnrolledAt);
        }
    }

    public class GetCurriculumEnrollmentByIdSpecification : Specification<CurriculumEnrollment>
    {
        public GetCurriculumEnrollmentByIdSpecification(int enrollmentId)
        {
            Query
                .Where(e => e.Id == enrollmentId);
        }
    }
}
