using MediatR;
using Resource.Application.Common.Interfaces;
using Resource.Application.Queries.Standard;

namespace Resource.Application.Handlers.Standard
{
    public class GetStandardByIdQueryHandler : IRequestHandler<GetStandardByIdQuery, Shared.Protos.Resource.Standard>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public GetStandardByIdQueryHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Shared.Protos.Resource.Standard> Handle(GetStandardByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var standard = await _unitOfWork.Standards.FindByIdAsync(request.Id, cancellationToken);
                if (standard == null)
                    throw new KeyNotFoundException($"Standard with ID {request.Id} not found.");

                return new Shared.Protos.Resource.Standard()
                {
                    Id = standard.Id,
                    StandardName = standard.StandardName,
                };
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"An error occurred while retrieving the Standard: {ex.Message}", ex);
            }
        }
    }
}
