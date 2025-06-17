using Classroom.Application.Common.Interfaces;
using Classroom.Application.Extensions.Mapping;
using Classroom.Application.Models.EnrollmentModels;
using Classroom.Application.Specifications.Enrollments;
using Infrastructure.Abstractions.Paging;
using MediatR;

namespace Classroom.Application.Features.Enrollments.Queries.GetEnrollmentList
{
    public class GetEnrollmentListQueryHandler
        : IRequestHandler<GetEnrollmentListQuery, PageList<EnrollmentModel>>
    {
        private readonly IClassroomUnitOfWork _unitOfWork;

        public GetEnrollmentListQueryHandler(IClassroomUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }

        public async Task<PageList<EnrollmentModel>> Handle(
            GetEnrollmentListQuery request,
            CancellationToken cancellationToken
        )
        {
            var param = request.EnrollmentParams;
            var spec = new EnrollmentsByStudentSpecification(param);

            var enrollments = await _unitOfWork.Enrollments.GetAllAsync(spec, cancellationToken);
            var totalCount = await _unitOfWork.Enrollments.CountAsync(spec, cancellationToken);
            var result = new PageList<EnrollmentModel>(
                enrollments.Select(x => x.ToEnrollmentModel()).ToList(),
                param.PageNumber,
                param.PageSize,
                totalCount
            );
            return result;
        }
    }
}
