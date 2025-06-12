using MediatR;
using Resource.Application.Common.Interfaces;
using Resource.Application.Queries.Standard;

namespace Resource.Application.Handlers.Standard
{
    public class GetStandardListQueryHandler : IRequestHandler<GetStandardListQuery, List<Shared.Protos.Resource.Standard>>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public GetStandardListQueryHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<Shared.Protos.Resource.Standard>> Handle(GetStandardListQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var standards = await _unitOfWork.Standards.GetAllAsync(cancellationToken: cancellationToken);
                return standards.Select(Standard => new Shared.Protos.Resource.Standard
                {
                    Id = Standard.Id,
                    StandardName = Standard.StandardName,
                }).ToList();
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"An error occurred while retrieving the Standard list: {ex.Message}", ex);
            }
        }
    }
}
