using MediatR;
using Resource.Application.Commands.Kit;
using Resource.Application.Common.Interfaces;
using Resource.Application.Specifications.Kits;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Kit
{
    public class UpdateKitCommandHandler
        : IRequestHandler<UpdateKitCommand, KitResponse>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public UpdateKitCommandHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<KitResponse> Handle(
            UpdateKitCommand request,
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
                    return null;

                if(!string.IsNullOrEmpty(request.Name))
                    kit.Name = request.Name;
                if (!string.IsNullOrEmpty(request.Description))
                    kit.Description = request.Description;

                await _unitOfWork.Kits.UpdateAsync(kit, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                var response = new KitResponse()
                {
                    Id = kit.Id,
                    Name = kit.Name,
                    Description = kit.Description
                };

                return response;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while updating the Kit: {ex.Message}",
                    ex
                );
            }
        }
    }
}
