using Classroom.Application.Common.Interfaces;
using Classroom.Application.Extensions.Mapping;
using Classroom.Application.Models.ClassroomModels;
using Classroom.Application.Models.EnrollmentModels;
using Classroom.Domain.Entities;
using Classroom.Domain.Enums;
using Infrastructure.Abstractions.Paging;
using Infrastructure.Common.Paging;
using MediatR;
using System.Linq.Expressions;

namespace Classroom.Application.Features.Enrollments.Queries.GetEnrollmentList
{
    public class GetEnrollmentListQueryHandler : IRequestHandler<GetEnrollmentListQuery, PageList<EnrollmentModel>>
    {
        private readonly IClassroomUnitOfWork _unitOfWork;
        public GetEnrollmentListQueryHandler(IClassroomUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }
        public async Task<PageList<EnrollmentModel>> Handle(GetEnrollmentListQuery request, CancellationToken cancellationToken)
        {
            var param = request.EnrollmentParams;
            var pageRequest = param.ToPageRequest();

            // Optional predicate
            Expression<Func<Enrollment, bool>>? predicate = c =>
                //(string.IsNullOrEmpty(param.Search) || c.Name.ToLower().Contains(param.Search)) &&
                (!param.Status.HasValue || c.Status == param.Status) &&
                (!param.StudentId.HasValue || c.StudentId == param.StudentId) &&
                (c.Status != EnrollmentStatus.Active);

            // Optional sort expression
            Expression<Func<Enrollment, object>>? sortExpression = param.OrderBy?.ToLower() switch
            {
                "name" => c => c.Classroom.Name,
                "enrolledAt" => c => c.EnrolledAt,
                _ => c => c.EnrolledAt
            };

            var pagedResult = await _unitOfWork.Enrollments.GetByPageFilter(
                predicate: predicate,
                pageRequest: pageRequest,
                sortExpression: sortExpression,
                cancellationToken: cancellationToken
            );
            return (PageList<EnrollmentModel>)pagedResult.MapTo(x => x.ToEnrollmentModel());
        }
    }
}
