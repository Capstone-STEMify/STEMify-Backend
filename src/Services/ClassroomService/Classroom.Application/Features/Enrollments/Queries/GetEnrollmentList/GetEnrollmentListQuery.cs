using Classroom.Application.Models.EnrollmentModels;
using Classroom.Application.Specifications.Enrollments;
using Infrastructure.Abstractions.Paging;
using MediatR;

namespace Classroom.Application.Features.Enrollments.Queries.GetEnrollmentList
{
    public class GetEnrollmentListQuery : IRequest<PageList<EnrollmentModel>>
    {
        public EnrollmentParams EnrollmentParams { get; set; }

        public GetEnrollmentListQuery(EnrollmentParams enrollmentParams)
        {
            EnrollmentParams =
                enrollmentParams ?? throw new ArgumentNullException(nameof(enrollmentParams));
        }
    }
}
