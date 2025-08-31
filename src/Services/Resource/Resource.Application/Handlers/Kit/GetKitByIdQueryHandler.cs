using MediatR;
using Resource.Application.Common.Interfaces;
using Resource.Application.Queries.Kit;
using Resource.Application.Specifications.Kits;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Kit
{
    public class GetKitByIdQueryHandler
        : IRequestHandler<GetKitByIdQuery, KitResponse>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public GetKitByIdQueryHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<KitResponse> Handle(
            GetKitByIdQuery request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var spec = new KitByIdSpecification(request.Id);
                var kit = await _unitOfWork.Kits.FirstOrDefaultAsync(
                    spec,
                    cancellationToken
                );

                if (kit == null)
                    throw new KeyNotFoundException($"Kit with ID {request.Id} not found.");

                var response = new KitResponse()
                {
                    Id = kit.Id,
                    Description = kit.Description,
                    Name = kit.Name,
                };

                return response;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while retrieving the Kit: {ex.Message}",
                    ex
                );
            }
        }
    }
}
