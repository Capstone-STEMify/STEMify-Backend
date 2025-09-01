using MediatR;
using Resource.Application.Common.Interfaces;
using Resource.Application.Common.Interfaces.Cache;
using Resource.Application.Queries.Curriculum;
using Resource.Application.Specifications.Curriculums;
using Resource.Domain.Entities;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Curriculum
{
    public class GetCurriculumByIdQueryHandler : IRequestHandler<GetCurriculumByIdQuery, CurriculumResponse>
    {
        private readonly IResourceUnitOfWork _unitOfWork;
        private readonly IUserCacheService _userCache;

        public GetCurriculumByIdQueryHandler(IResourceUnitOfWork unitOfWork, IUserCacheService userCache)
        {
            _unitOfWork = unitOfWork;
            _userCache = userCache;
        }

        public async Task<CurriculumResponse> Handle(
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

                //if (user == null)
                //{
                //    throw new UnauthorizedAccessException(
                //        $"User with ID {curriculum.CreatedByUserId} does not exist."
                //    );
                //}

                var response = new CurriculumResponse
                {
                    Id = curriculum.Id,
                    Title = curriculum.Title,
                    ImageUrl = curriculum.ImageUrl,
                    Description = curriculum.Description,
                    Code = curriculum.Code,
                    Status = (CurriculumStatus)curriculum.Status,
                    CreatedByUserId = curriculum.CreatedByUserId.ToString(),
                    CreatedDate = Google.Protobuf.WellKnownTypes.Timestamp.FromDateTimeOffset(
                        curriculum.CreatedDate
                    ),
                    LastModifiedDate =
                        curriculum.LastModifiedDate != null
                            ? Google.Protobuf.WellKnownTypes.Timestamp.FromDateTimeOffset(
                                curriculum.LastModifiedDate.Value
                            )
                            : null,
                    CreatedByUserName = user?.Name ?? curriculum.CreatedByUserId,
                    CourseCount = curriculum.CurriculumCourses.Count
                };

                response.KitIds.AddRange(
                    curriculum.CurriculumKits?.Select(cc => cc.KitId) ?? Enumerable.Empty<int>()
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
