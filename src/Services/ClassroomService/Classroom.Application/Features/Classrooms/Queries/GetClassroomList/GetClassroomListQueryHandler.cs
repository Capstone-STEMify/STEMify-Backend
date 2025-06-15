using Classroom.Application.Common.Interfaces;
using Classroom.Application.Extensions.Mapping;
using Classroom.Application.Models.ClassroomModels;
using Classroom.Application.Queries.Classrooms;
using Classroom.Domain.Enums;
using Infrastructure.Abstractions.Paging;
using Infrastructure.Common.Paging;
using MediatR;
using System.Linq.Expressions;

namespace Classroom.Application.Features.Classrooms.Queries.GetClassroomList
{
    public class GetClassroomListQueryHandler(IClassroomUnitOfWork unitOfWork) : IRequestHandler<GetClassroomListQuery, PageList<ClassroomModel>>
    {
        private readonly IClassroomUnitOfWork _unitOfWork = unitOfWork;

        public async Task<PageList<ClassroomModel>> Handle(GetClassroomListQuery request, CancellationToken cancellationToken)
        {
            var param = request.ClassroomParams;
            var pageRequest = param.ToPageRequest();

            // Optional predicate
            Expression<Func<Domain.Entities.Classroom, bool>>? predicate = c =>
                (string.IsNullOrEmpty(param.Search) || c.Name.ToLower().Contains(param.Search)) &&
                (!param.Status.HasValue || c.Status == param.Status) &&
                (!param.TeacherId.HasValue || c.TeacherId == param.TeacherId) &&
                (c.Status != ClassroomStatus.Deleted);

            // Optional sort expression
            Expression<Func<Domain.Entities.Classroom, object>>? sortExpression = param.OrderBy?.ToLower() switch
            {
                "name" => c => c.Name,
                "createddate" => c => c.CreatedAt,
                _ => c => c.CreatedAt
            };

            var pagedResult = await _unitOfWork.Classrooms.GetByPageFilter(
                predicate: predicate,
                pageRequest: pageRequest,
                sortExpression: sortExpression,
                cancellationToken: cancellationToken
            );
            return (PageList<ClassroomModel>)pagedResult.MapTo(x => x.ToClassroomModel());
        }
    }
}
