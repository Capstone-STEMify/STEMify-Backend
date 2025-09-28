using MediatR;
using Resource.Application.Common.Interfaces;
using Resource.Application.Common.Interfaces.Cache;
using Resource.Application.Queries.Course;
using Resource.Application.Specifications.Courses;
using Resource.Domain.Entities;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Course
{
    public class GetCourseByIdQueryHandler : IRequestHandler<GetCourseByIdQuery, CourseDetail>
    {
        private readonly IResourceUnitOfWork _unitOfWork;
        private readonly IUserCacheService _userCache;

        public GetCourseByIdQueryHandler(IResourceUnitOfWork unitOfWork, IUserCacheService userCache)
        {
            _unitOfWork = unitOfWork;
            _userCache = userCache;
        }

        public async Task<CourseDetail> Handle(
            GetCourseByIdQuery request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var spec = new CourseByIdSpecification(request.Id);
                var course = await _unitOfWork.Courses.FirstOrDefaultAsync(spec, cancellationToken);

                if (course == null)
                    throw new KeyNotFoundException($"Course with ID {request.Id} not found.");

                var user = await _userCache.GetByIdAsync(Guid.Parse(course.CreatedByUserId), cancellationToken);

                //if (user == null)
                //{
                //    throw new UnauthorizedAccessException(
                //        $"User with ID {course.CreatedByUserId} does not exist."
                //    );
                //}

                var response = new CourseDetail
                {
                    Id = course.Id,
                    Title = course.Title,
                    ImageUrl = course.ImageUrl,
                    Slug = course.Slug,
                    Description = course.Description,
                    Code = course.Code,
                    Prerequisites = course.Prerequisites,
                    StudentTasks = course.StudentTasks,
                    Level = (CourseLevel)course.Level,
                    Duration = course.Lessons.Sum(c => c.Duration),
                    Status = (CourseStatus)course.Status,
                    CreatedByUserId = course.CreatedByUserId.ToString(),
                    AgeRangeId = course.AgeRangeId,
                    CreatedDate = Google.Protobuf.WellKnownTypes.Timestamp.FromDateTimeOffset(
                        course.CreatedDate
                    ),
                    LastModifiedDate =
                        course.LastModifiedDate != null
                            ? Google.Protobuf.WellKnownTypes.Timestamp.FromDateTimeOffset(
                                course.LastModifiedDate.Value
                            )
                            : null,
                    AgeRangeLabel = course.AgeRange?.AgeRangeLabel,
                    CreatedByUserName = user?.Name ?? course.CreatedByUserId,
                    Kits = course.Kit == null ? null : new CourseKitDetail
                    {
                        Id = course.Kit.Id,
                        Name = course.Kit.Name,
                        Description = course.Kit.Description,
                        TotalComponents = course.Kit.Components?.Count ?? 0,
                        KitImages = { course.Kit.KitImages?.Select(ki => new CourseKitImageDetail
                            {
                                Id = ki.Id,
                                ImageUrl = ki.ImageUrl,
                                AltText = ki.AltText
                            }) ?? Enumerable.Empty<CourseKitImageDetail>()
                        },
                        KitComponents = { course.Kit.Components?.Select(comp => new CourseComponentDetail
                            {
                                Id = comp.Id,
                                Name = comp.Name,
                                ImageUrl = comp.ImageUrl,
                                Description = comp.Description,
                                Quantity = comp.Quantity,
                                IsMainComponent = comp.IsMainComponent
                            }) ?? Enumerable.Empty<CourseComponentDetail>()
                        }
                    }
                };

                response.SkillNames.AddRange(
                    course
                        .Lessons?.SelectMany(lesson =>
                            lesson.LessonSkills ?? Enumerable.Empty<LessonSkill>()
                        )
                        .Where(ls =>
                            ls.Skill != null && !string.IsNullOrWhiteSpace(ls.Skill.SkillName)
                        )
                        .Select(ls => ls.Skill.SkillName)
                        .Distinct() ?? Enumerable.Empty<string>()
                );

                response.TopicNames.AddRange(
                    course
                        .Lessons?.SelectMany(lesson =>
                            lesson.LessonTopics ?? Enumerable.Empty<LessonTopic>()
                        )
                        .Where(ls => ls.Topic != null && !string.IsNullOrWhiteSpace(ls.Topic.Name))
                        .Select(ls => ls.Topic.Name)
                        .Distinct() ?? Enumerable.Empty<string>()
                );

                response.StandardNames.AddRange(
                    course
                        .Lessons?.SelectMany(lesson =>
                            lesson.LessonStandards ?? Enumerable.Empty<LessonStandard>()
                        )
                        .Where(ls =>
                            ls.Standard != null && !string.IsNullOrWhiteSpace(ls.Standard.Name)
                        )
                        .Select(ls => ls.Standard.Name)
                        .Distinct() ?? Enumerable.Empty<string>()
                );

                response.LessonIds.AddRange(
                    course.Lessons?.Select(l => l.Id) ?? Enumerable.Empty<int>()
                );

                response.CurriculumIds.AddRange(
                    course.CurriculumCourses?.Select(cc => cc.CurriculumId) ?? Enumerable.Empty<int>()
                );

                return response;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while retrieving the course: {ex.Message}",
                    ex
                );
            }
        }
    }
}
