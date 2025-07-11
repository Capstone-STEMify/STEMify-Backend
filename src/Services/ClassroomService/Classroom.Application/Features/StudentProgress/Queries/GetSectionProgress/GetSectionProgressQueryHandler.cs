using Classroom.Application.Common.Interfaces;
using Classroom.Application.Models.ProgressModels;
using Infrastructure.Abstractions.Paging;
using MediatR;

namespace Classroom.Application.Features.StudentProgress.Queries.GetSectionProgress
{
    public class GetSectionProgressQueryHandler
        : IRequestHandler<GetSectionProgressQuery, PageList<StudentSectionProgressModel>>
    {
        private readonly IClassroomUnitOfWork _unitOfWork;

        public GetSectionProgressQueryHandler(IClassroomUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }

        public async Task<PageList<StudentSectionProgressModel>> Handle(
            GetSectionProgressQuery request,
            CancellationToken cancellationToken
        )
        {
            var sectionProgress = await _unitOfWork.SectionProgress.FindAsync(
                predicate: lp =>
                    lp.LessonProgress.EnrollmentId == request.EnrollmentId
                    && lp.LessonProgress.LessonId == request.LessonId,
                cancellationToken: cancellationToken
            );
            return new PageList<StudentSectionProgressModel>(
                Items: sectionProgress
                    .Select(lp => new StudentSectionProgressModel
                    {
                        Id = lp.Id,
                        SectionId = lp.SectionId,
                        Status = lp.Status.ToString(),
                        CompletedAt = lp.CompletedAt,
                    })
                    .ToList(),
                TotalCount: sectionProgress.Count,
                PageNumber: 1, // Assuming single page for simplicity
                PageSize: sectionProgress.Count
            );
        }
    }
}
