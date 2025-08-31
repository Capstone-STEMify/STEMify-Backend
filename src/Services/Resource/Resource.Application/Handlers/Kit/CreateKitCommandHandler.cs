using MediatR;
using Resource.Application.Commands.Kit;
using Resource.Application.Common.Interfaces;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Kit
{
    public class CreateKitCommandHandler
        : IRequestHandler<CreateKitCommand, KitResponse>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public CreateKitCommandHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<KitResponse> Handle(
            CreateKitCommand request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var kit = new Domain.Entities.Kit 
                { 
                    Name = request.Name, 
                    Description = request.Description 
                };

                await _unitOfWork.Kits.AddAsync(kit, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                return new KitResponse() 
                { 
                    Id = kit.Id,
                    Name = kit.Name,
                    Description = kit.Description
                };
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while creating the Kit: {ex.Message}",
                    ex
                );
            }
        }
    }
}
