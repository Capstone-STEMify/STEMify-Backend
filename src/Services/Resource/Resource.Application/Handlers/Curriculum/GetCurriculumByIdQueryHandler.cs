using MediatR;
using Resource.Application.Common.Interfaces;
using Resource.Application.Common.Interfaces.Cache;
using Resource.Application.Queries.Curriculum;
using Resource.Application.Specifications.Curriculums;
using Resource.Domain.Entities;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Curriculum
{
    public class GetCurriculumByIdQueryHandler : IRequestHandler<GetCurriculumByIdQuery, CurriculumDetails>
    {
        private readonly IResourceUnitOfWork _unitOfWork;
        private readonly IUserCacheService _userCache;

        public GetCurriculumByIdQueryHandler(IResourceUnitOfWork unitOfWork, IUserCacheService userCache)
        {
            _unitOfWork = unitOfWork;
            _userCache = userCache;
        }

        public async Task<CurriculumDetails> Handle(
            GetCurriculumByIdQuery request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var spec = new CurriculumByIdSpecification(request.Id);
                var curriculum = await _unitOfWork.Curriculums.FirstOrDefaultAsync(spec, cancellationToken);

                if (curriculum == null)
                    throw new KeyNotFoundException($"Curriculum with ID {request.Id} not found.");

                var user = await _userCache.GetByIdAsync(Guid.Parse(curriculum.CreatedByUserId), cancellationToken);

                var response = new CurriculumDetails
                {
                    Id = curriculum.Id,
                    Title = curriculum.Title ?? string.Empty,
                    Code = curriculum.Code ?? string.Empty,
                    ImageUrl = curriculum.ImageUrl ?? string.Empty,
                    Description = curriculum.Description ?? string.Empty,
                    Status = (CurriculumStatus)curriculum.Status,
                    CreatedByUserId = curriculum.CreatedByUserId ?? string.Empty,
                    CreatedDate = Google.Protobuf.WellKnownTypes.Timestamp.FromDateTimeOffset(curriculum.CreatedDate),
                    LastModifiedDate = curriculum.LastModifiedDate != null
                        ? Google.Protobuf.WellKnownTypes.Timestamp.FromDateTimeOffset(curriculum.LastModifiedDate.Value)
                        : null,
                    ApprovedByUserId = curriculum.ApprovedByUserId ?? string.Empty,
                    ApprovedAt = curriculum.ApprovedAt != null
                        ? Google.Protobuf.WellKnownTypes.Timestamp.FromDateTime(curriculum.ApprovedAt.Value)
                        : null,
                    CreatedByUserName = user?.Name ?? curriculum.CreatedByUserId,
                    CourseCount = curriculum.CurriculumCourses.Count
                };

                // Map related courses
                response.Courses.AddRange(
                    curriculum.CurriculumCourses.Select(cc => new CourseDetails
                    {
                        Id = cc.Course.Id,
                        Title = cc.Course.Title ?? string.Empty,
                        Code = cc.Course.Code ?? string.Empty,
                        ImageUrl = cc.Course.ImageUrl ?? string.Empty,
                        Description = cc.Course.Description ?? string.Empty,
                        Duration = cc.Course.Duration,
                        Status = cc.Course.Status.ToString(),
                        Level = cc.Course.Level.ToString(),
                        AgeRangeLabel = cc.Course.AgeRange?.AgeRangeLabel ?? string.Empty,
                        CreatedDate = Google.Protobuf.WellKnownTypes.Timestamp.FromDateTimeOffset(cc.Course.CreatedDate),
                        CourseOrderIndex = cc.CourseOrderIndex
                    })
                );

                // Map related kits
                response.Kits.AddRange(
                    curriculum.CurriculumCourses
                        .Select(cc => cc.Course.Kit)
                        .Where(kit => kit != null)
                        .GroupBy(kit => kit.Id)
                        .Select(g => g.First())
                        .Select(kit => new KitDetails
                        {
                            Id = kit.Id,
                            Name = kit.Name ?? string.Empty,
                            Description = kit.Description ?? string.Empty,
                            TotalComponents = kit.TotalComponents,
                            KitImages = { kit.KitImages.Select(ki => new KitImageDetails
                                {
                                    Id = ki.Id,
                                    ImageUrl = ki.ImageUrl ?? string.Empty,
                                    AltText = ki.AltText ?? string.Empty
                                })
                            }
                        })
                );

                response.Skills.AddRange(
                   curriculum.CurriculumCourses
                       .SelectMany(cc => cc.Course.Lessons != null ? cc.Course.Lessons : Enumerable.Empty<Resource.Domain.Entities.Lesson>())
                       .SelectMany(lesson => lesson.LessonSkills != null ? lesson.LessonSkills : Enumerable.Empty<Resource.Domain.Entities.LessonSkill>())
                       .Where(ls => ls.Skill != null && !string.IsNullOrWhiteSpace(ls.Skill.SkillName))
                       .Select(ls => ls.Skill.SkillName)
                       .Distinct()
                );

                response.Topics.AddRange(
                    curriculum.CurriculumCourses
                        .SelectMany(cc => cc.Course.Lessons != null ? cc.Course.Lessons : Enumerable.Empty<Resource.Domain.Entities.Lesson>())
                        .SelectMany(lesson => lesson.LessonTopics != null ? lesson.LessonTopics : Enumerable.Empty<Resource.Domain.Entities.LessonTopic>())
                        .Where(lt => lt.Topic != null && !string.IsNullOrWhiteSpace(lt.Topic.Name))
                        .Select(lt => lt.Topic.Name)
                        .Distinct()
                );

                return response;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while retrieving the curriculum: {ex.Message}",
                    ex
                );
            }
        }
    }
}