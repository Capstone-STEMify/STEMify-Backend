using MediatR;
using Resource.Application.Common.Interfaces;
using Resource.Application.Queries.ProgramLearningOutcome;
using Resource.Application.Specifications.ProgramLearningOutcomes;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.ProgramLearningOutcome
{
    public class GetProgramLearningOutcomeListQueryHandler : IRequestHandler<GetProgramLearningOutcomeListQuery, ProgramLearningOutcomeList>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public GetProgramLearningOutcomeListQueryHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ProgramLearningOutcomeList> Handle(
            GetProgramLearningOutcomeListQuery request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var spec = new ProgramLearningOutcomeWithIncludesSpecification();
                var standards = await _unitOfWork.ProgramLearningOutcomes.GetAllAsync(spec, cancellationToken);

                var standardList = new ProgramLearningOutcomeList();
                foreach (var standard in standards)
                {
                    var response = new ProgramLearningOutcomeResponse
                    {
                        Id = standard.Id,
                        Name = standard.Name,
                        Description = standard.Description,
                        CurriculumId = standard.CurriculumId,
                    };
                    standardList.ProgramLearningOutcomes.Add(response);
                }

                return standardList;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while retrieving the ProgramLearningOutcome list: {ex.Message}",
                    ex
                );
            }
        }
    }
}
