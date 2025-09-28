using MediatR;
using Resource.Application.Common.Interfaces;
using Resource.Application.Queries.Component;
using Resource.Application.Specifications.Components;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Component
{
    public class GetComponentListQueryHandler : IRequestHandler<GetComponentListQuery, ComponentList>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public GetComponentListQueryHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ComponentList> Handle(
            GetComponentListQuery request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var spec = new ComponentWithIncludesSpecification();
                var components = await _unitOfWork.Components.GetAllAsync(spec, cancellationToken);

                var componentList = new ComponentList();
                foreach (var component in components)
                {
                    var response = new ComponentResponse
                    {
                        Id = component.Id,
                        KitId = component.KitId,
                        ImageUrl = component.ImageUrl,
                        Description = component.Description,
                        IsMainComponent = component.IsMainComponent,
                        Quantity = component.Quantity,
                        Name = component.Name,
                    };
                    componentList.Components.Add(response);
                }

                return componentList;
            }
            catch (Exception ex)
            {
                throw new ApplicationException(
                    $"An error occurred while retrieving the Component list: {ex.Message}",
                    ex
                );
            }
        }
    }
}
