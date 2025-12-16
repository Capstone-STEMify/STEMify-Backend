using MediatR;
using Resource.Application.Common.Interfaces;
using Resource.Application.Queries.Curriculum;
using Resource.Application.Specifications.Curriculums;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Curriculum
{
    public class GetCurriculumRelationsQueryHandler : IRequestHandler<GetCurriculumRelationsQuery, CurriculumRelationsResponse>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public GetCurriculumRelationsQueryHandler(
            IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CurriculumRelationsResponse> Handle(
            GetCurriculumRelationsQuery request,
            CancellationToken cancellationToken
        )
        {
            var spec = new CurriculumByIdSpecification(request.Id);
            var curriculum = await _unitOfWork.Curriculums.FirstOrDefaultAsync(spec, cancellationToken);

            if (curriculum == null)
                throw new KeyNotFoundException($"Curriculum with ID {request.Id} not found.");

            var response = new CurriculumRelationsResponse();

            // Map related courses
            response.CourseIds.AddRange(
                curriculum.CurriculumCourses.Select(ce => ce.CourseId)
                .Distinct()
            );

            response.EmulationIds.AddRange(
                curriculum.CurriculumEmulations
                .Select(ce => ce.EmulationId)
                .Where(id => !string.IsNullOrWhiteSpace(id))
                .Distinct()
            );

            return response;
        }
    }
}