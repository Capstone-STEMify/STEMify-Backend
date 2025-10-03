using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using MediatR;
using Product.Application.Features.EducationalProducts.Commands.CreateEducationalProduct;
using Product.Application.Features.EducationalProducts.Commands.DeleteKitProduct;
using Product.Application.Features.EducationalProducts.Commands.UpdateEducationalProduct;
using Product.Application.Features.EducationalProducts.Queries.GetEducationalProductById;
using Product.Application.Features.EducationalProducts.Queries.GetEducationalProductList;
using Product.Domain.Enums;
using Shared.Enums;
using Shared.Protos.Product;

namespace Product.API.Services
{
    public class EducationalProductGrpcService 
        : GrpcEducationalProductService.GrpcEducationalProductServiceBase
    {
        private readonly IMediator _mediator;
        public EducationalProductGrpcService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public override async Task<GrpcEducationalProductResponse> CreateEducationalProduct(
            CreateEducationalProductRequest request,
            ServerCallContext context
        )
        {
            var command = new CreateEducationalProductCommand
            {
                CreatedByUserId = request.CreatedByUserId,
                ResourceId = request.ResourceId,
                ResourceType = (Domain.Enums.ResourceType)request.ResourceType,
                Price = request.Price,
            };
            var result = await _mediator.Send(command);
            return result;
        }

        public override async Task<GrpcEducationalProductResponse> GetEducationalProductById(
            GetEducationalProductRequest request,
            ServerCallContext context
        )
        {
            var query = new GetEducationalProductByIdQuery
            {
                Id = request.Id
            };
            var result = await _mediator.Send(query);
            return result;
        }

        public async override Task<GrpcEducationalProductResponse> UpdateEducationalProduct(UpdateEducationalProductRequest request, ServerCallContext context)
        {
            var query = new UpdateEducationalProductCommand
            {
                Id = request.Id,
                Price = request.Price,
                Status = request.Status
            };
            var result = await _mediator.Send(query);
            return result;
        }

        public override async Task<Empty> DeleteEducationalProduct(DeleteEducationalProductRequest request, ServerCallContext context)
        {
            var query = new DeleteEducationalProductCommand
            {
                Id = request.Id
            };
            await _mediator.Send(query);
            return new Empty();
        }

        public override async Task<GrpcPagedEducationalProductsResponse> GetPagedEducationalProducts(GetEducationalProductParams request, ServerCallContext context)
        {
            var requestParams = new GetEducationalProductListQuery
            {
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                Search = request.Search,
                OrderBy = request.OrderBy,
                IsDescending = request.SortDirection != null && request.SortDirection == SortDirection.Desc.ToString(),
                Status = request.Status != null ? System.Enum.Parse<Domain.Enums.EducationalProductStatus>(request.Status) : null,
                MinPrice = request.MinPrice,
                MaxPrice = request.MaxPrice,
                ResourceType = request.ResourceType != null ? System.Enum.Parse<Domain.Enums.ResourceType>(request.ResourceType) : null,
            };
            return await _mediator.Send(requestParams);
        }
    }
}
