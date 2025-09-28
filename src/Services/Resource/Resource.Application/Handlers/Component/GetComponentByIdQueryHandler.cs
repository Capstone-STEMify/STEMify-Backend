using MediatR;
using Resource.Application.Common.Interfaces;
using Resource.Application.Queries.Component;
using Resource.Application.Specifications.Components;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Component
{
    public class GetComponentByIdQueryHandler
        : IRequestHandler<GetComponentByIdQuery, ComponentResponse>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public GetComponentByIdQueryHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ComponentResponse> Handle(
            GetComponentByIdQuery request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var spec = new ComponentByIdSpecification(request.Id);
                var component = await _unitOfWork.Components.FirstOrDefaultAsync(
                    spec,
                    cancellationToken
                );

                if (component == null)
                    throw new KeyNotFoundException($"Component with ID {request.Id} not found.");

                var response = new ComponentResponse()
                {
                    Id = component.Id,
                    KitId = component.KitId,
                    ImageUrl = component.ImageUrl,
                    Description = component.Description,
                    IsMainComponent = component.IsMainComponent,
                    Quantity = component.Quantity,
                    Name = component.Name,
                };

                return response;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while retrieving the Component: {ex.Message}",
                    ex
                );
            }
        }
    }
}
