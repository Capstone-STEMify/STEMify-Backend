using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using MediatR;
using Resource.Application.Commands.Kit;
using Resource.Application.Models.KitImage;
using Resource.Application.Queries.Kit;
using Shared.Protos.Resource;

namespace Resource.API.Services
{
    public class KitGrpcService : KitService.KitServiceBase
    {
        private readonly IMediator _mediator;

        public KitGrpcService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public override async Task<KitResponse> CreateKit(
            CreateKitRequest request,
            ServerCallContext context
        )
        {
            try
            {
                var command = new CreateKitCommand
                {
                    Name = request.Name,
                    Description = request.Description,
                    Images = request.Images.Select(img => new KitImageUploadDto
                    {
                        ImageBytes = img.ImageUrl.ToByteArray(),
                        AltText = img.AltText
                    }).ToList()
                };

                var result = await _mediator.Send(command);
                return result;
            }
            catch (Exception ex)
            {
                throw new RpcException(
                    new Status(StatusCode.Internal, $"CreateKit failed: {ex.Message}")
                );
            }
        }

        public override async Task<KitDetail> GetKit(
            GetKitRequest request,
            ServerCallContext context
        )
        {
            try
            {
                var query = new GetKitByIdQuery(request.Id);
                var result = await _mediator.Send(query);

                if (result == null)
                    throw new RpcException(
                        new Status(StatusCode.NotFound, $"Kit with ID {request.Id} not found.")
                    );

                return result;
            }
            catch (Exception ex)
            {
                throw new RpcException(
                    new Status(StatusCode.Internal, $"GetKit failed: {ex.Message}")
                );
            }
        }

        public override async Task<KitResponse> UpdateKit(
            UpdateKitRequest request,
            ServerCallContext context
        )
        {
            try
            {
                var command = new UpdateKitCommand
                {
                    Id = request.Id,
                    Name = request.Name,
                    Description = request.Description,
                    Images = request.Images.Select(img => new KitImageUploadDto
                    {
                        ImageBytes = img.ImageUrl.ToByteArray(),
                        AltText = img.AltText
                    }).ToList()
                };

                var result = await _mediator.Send(command);
                return result;
            }
            catch (Exception ex)
            {
                throw new RpcException(
                    new Status(StatusCode.Internal, $"UpdateKit failed: {ex.Message}")
                );
            }
        }

        public override async Task<Empty> DeleteKit(
            DeleteKitRequest request,
            ServerCallContext context
        )
        {
            try
            {
                var command = new DeleteKitCommand { Id = request.Id };
                await _mediator.Send(command);

                return new Empty();
            }
            catch (Exception ex)
            {
                throw new RpcException(
                    new Status(StatusCode.Internal, $"DeleteKit failed: {ex.Message}")
                );
            }
        }

        public override async Task<KitList> ListKits(
            Empty request,
            ServerCallContext context
        )
        {
            try
            {
                var result = await _mediator.Send(new GetKitListQuery());
                return result;
            }
            catch (Exception ex)
            {
                throw new RpcException(
                    new Status(StatusCode.Internal, $"ListKits failed: {ex.Message}")
                );
            }
        }

        public override async Task<PagedKitList> QueryKits(
            QueryKitsRequest request,
            ServerCallContext context
        )
        {
            try
            {
                var query = new QueryKitsQuery
                {
                    Search = request.Search,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize,
                    OrderBy = request.OrderBy,
                };
                var result = await _mediator.Send(query);

                return result;
            }
            catch (Exception ex)
            {
                throw new RpcException(
                    new Status(StatusCode.Internal, $"QueryKits failed: {ex.Message}")
                );
            }
        }
    }
}
