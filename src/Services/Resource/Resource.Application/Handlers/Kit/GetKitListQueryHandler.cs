using MediatR;
using Resource.Application.Common.Interfaces;
using Resource.Application.Queries.Kit;
using Resource.Application.Specifications.Kits;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Kit
{
    public class GetKitListQueryHandler : IRequestHandler<GetKitListQuery, KitList>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public GetKitListQueryHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<KitList> Handle(
            GetKitListQuery request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var spec = new KitWithIncludesSpecification();
                var kits = await _unitOfWork.Kits.GetAllAsync(spec, cancellationToken);

                var kitList = new KitList();
                foreach (var kit in kits)
                {
                    var response = new KitResponse
                    {
                        Id = kit.Id,
                        Name = kit.Name,
                        Description = kit.Description
                    };
                    kitList.Kits.Add(response);
                }

                return kitList;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while retrieving the Kit list: {ex.Message}",
                    ex
                );
            }
        }
    }
}
