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
                         && e.Status != EnrollmentStatus.Dropped)
                .OrderByDescending(e => e.EnrolledAt);
        }
    }
}
