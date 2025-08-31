using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using MediatR;
using Resource.Application.Commands.KitImage;
using Resource.Application.Queries.KitImage;
using Shared.Protos.Resource;

namespace Resource.API.Services
{
    public class KitImageGrpcService : KitImageService.KitImageServiceBase
    {
        private readonly IMediator _mediator;

        public KitImageGrpcService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public override async Task<KitImageResponse> CreateKitImage(
            CreateKitImageRequest request,
            ServerCallContext context
        )
        {
            try
            {
                var command = new CreateKitImageCommand
                {
                    KitId = request.KitId,
                    ImageBytes = request.Image?.ToByteArray(),
                    AltText = request.AltText,
                };

                var result = await _mediator.Send(command);
                return result;
            }
            catch (Exception ex)
            {
                throw new RpcException(
                    new Status(StatusCode.Internal, $"CreateKitImage failed: {ex.Message}")
                );
            }
        }

        public override async Task<KitImageResponse> GetKitImage(
            GetKitImageRequest request,
            ServerCallContext context
        )
        {
            try
            {
                var query = new GetKitImageByIdQuery(request.Id);
                var result = await _mediator.Send(query);

                if (result == null)
                    throw new RpcException(
                        new Status(StatusCode.NotFound, $"KitImage with ID {request.Id} not found.")
                    );

                return result;
            }
            catch (Exception ex)
            {
                throw new RpcException(
                    new Status(StatusCode.Internal, $"GetKitImage failed: {ex.Message}")
                );
            }
        }

        public override async Task<KitImageResponse> UpdateKitImage(
            UpdateKitImageRequest request,
            ServerCallContext context
        )
        {
            try
            {
                var command = new UpdateKitImageCommand
                {
                    Id = request.Id,
                    AltText = request.AltText,
                    ImageBytes = request.Image?.ToByteArray(),
                };

                var result = await _mediator.Send(command);
                return result;
            }
            catch (Exception ex)
            {
                throw new RpcException(
                    new Status(StatusCode.Internal, $"UpdateKitImage failed: {ex.Message}")
                );
            }
        }

        public override async Task<Empty> DeleteKitImage(
            DeleteKitImageRequest request,
            ServerCallContext context
        )
        {
            try
            {
                var command = new DeleteKitImageCommand { Id = request.Id };
                await _mediator.Send(command);

                return new Empty();
            }
            catch (Exception ex)
            {
                throw new RpcException(
                    new Status(StatusCode.Internal, $"DeleteKitImage failed: {ex.Message}")
                );
            }
        }

        public override async Task<KitImageList> ListKitImages(Empty request, ServerCallContext context)
        {
            try
            {
                var result = await _mediator.Send(new GetKitImageListQuery());

                return result;
            }
            catch (Exception ex)
            {
                throw new RpcException(
                    new Status(StatusCode.Internal, $"ListKitImages failed: {ex.Message}")
                );
            }
        }

        public override async Task<PagedKitImageList> QueryKitImages(
            QueryKitImagesRequest request,
            ServerCallContext context
        )
        {
            try
            {
                var query = new QueryKitImagesQuery
                {
                    Search = request.Search,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize,
                    OrderBy = request.OrderBy,
                    KitId = request.KitId,
                };
                var result = await _mediator.Send(query);
                return result;
            }
            catch (Exception ex)
            {
                throw new RpcException(
                    new Status(StatusCode.Internal, $"QueryKitImages failed: {ex.Message}")
                );
            }
        }
    }
}
