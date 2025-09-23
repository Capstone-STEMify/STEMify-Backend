using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using MediatR;
using Resource.Application.Commands.LessonAsset;
using Resource.Application.Models.Lesson;
using Shared.Protos.Resource;

namespace Resource.API.Services
{
    public class LessonAssetGrpcService : LessonAssetService.LessonAssetServiceBase
    {
        private readonly IMediator _mediator;

        public LessonAssetGrpcService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async override Task<Empty> CreateLessonAssets(
            CreateLessonAssetsRequets request, ServerCallContext context)
        {
            try
            {
                var command = new CreateLessonAssetsCommand
                {
                    Assets = request.LessonAssets.Select(a => new CreateLessonAssetRequest
                    {
                        Name = a.Name,
                        AssetBytes = a.AssetBytes.ToByteArray(),
                        LessonId = request.LessonId,
                    }).ToList()
                };

                var result = await _mediator.Send(command);
                return new Empty();
            }
            catch (Exception ex)
            {
                throw new RpcException(
                    new Status(StatusCode.Internal, $"Create Lesson Assets failed: {ex.Message}")
                );
            }
        }
    }
}
