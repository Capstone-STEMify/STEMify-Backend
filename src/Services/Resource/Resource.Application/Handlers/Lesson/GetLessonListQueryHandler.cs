using MediatR;
using Resource.Application.Common.Interfaces;
using Resource.Application.Queries.Lesson;
using Resource.Application.Specifications.Lessons;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Lesson
{
    public class GetLessonListQueryHandler : IRequestHandler<GetLessonListQuery, LessonList>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public GetLessonListQueryHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<LessonList> Handle(
            GetLessonListQuery request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var spec = new LessonWithIncludesSpecification();
                var lessons = await _unitOfWork.Lessons.GetAllAsync(spec, cancellationToken);

                var list = new LessonList();
                foreach (var lesson in lessons)
                {
                    var response = new LessonResponse
                    {
                        Id = lesson.Id,
                        Description = lesson.Description,
                        Duration = lesson.Duration,
                        Status = (LessonStatus)lesson.Status,
                        OrderIndex = lesson.OrderIndex,
                        Title = lesson.Title,
                        ImageUrl = lesson.ImageUrl,
                        CreatedByUserId = lesson.CreatedByUserId.ToString(),
                        CourseId = lesson.CourseId,
                        CreatedDate = Google.Protobuf.WellKnownTypes.Timestamp.FromDateTimeOffset(
                            lesson.CreatedDate
                        ),
                        LastModifiedDate =
                            lesson.LastModifiedDate != null
                                ? Google.Protobuf.WellKnownTypes.Timestamp.FromDateTimeOffset(
                                    lesson.LastModifiedDate.Value
                                )
                                : null,
                        AgeRangeLabel = lesson.Course?.AgeRange?.AgeRangeLabel,
                    };

                    response.SectionIds.AddRange(
                        lesson.Sections?.Select(x => x.Id) ?? Enumerable.Empty<int>()
                    );

                    response.CategoryNames.AddRange(
                        lesson
                            .Course?.CourseCategories?.Where(cc =>
                                cc.Category != null
                                && !string.IsNullOrEmpty(cc.Category.CategoryName)
                            )
                            .Select(cc => cc.Category.CategoryName) ?? Enumerable.Empty<string>()
                    );

                    response.SkillNames.AddRange(
                        lesson
                            .Course?.CourseSkills?.Where(cc =>
                                cc.Skill != null && !string.IsNullOrEmpty(cc.Skill.SkillName)
                            )
                            .Select(cc => cc.Skill.SkillName) ?? Enumerable.Empty<string>()
                    );

                    response.StandardNames.AddRange(
                        lesson
                            .Course?.CourseStandards?.Where(cc =>
                                cc.Standard != null
                                && !string.IsNullOrEmpty(cc.Standard.StandardName)
                            )
                            .Select(cc => cc.Standard.StandardName) ?? Enumerable.Empty<string>()
                    );

                    list.Lessons.Add(response);
                }

                return list;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while retrieving the lesson list: {ex.Message}",
                    ex
                );
            }
        }
    }
}
