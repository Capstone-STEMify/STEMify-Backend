using Grpc.Core;
using MediatR;
using Resource.Application.Commands.AgeRange;
using Resource.Application.Queries.AgeRange;
using Shared.Protos.Resource;
using Google.Protobuf.WellKnownTypes;

namespace Resource.API.Services
{
    public class AgeRangeGrpcService : AgeRangeService.AgeRangeServiceBase
    {
        private readonly IMediator _mediator;

        public AgeRangeGrpcService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public override async Task<AgeRange> CreateAgeRange(CreateAgeRangeRequest request, ServerCallContext context)
        {
            try
            {
                var command = new CreateAgeRangeCommand
                {
                    AgeRangeLabel = request.AgeRangeLabel,
                    MinAge = request.MinAge,
                    MaxAge = request.MaxAge,
                };

                var result = await _mediator.Send(command);
                return result;
            }
            catch (Exception ex)
            {
                throw new RpcException(new Status(StatusCode.Internal, $"CreateAgeRange failed: {ex.Message}"));
            }
        }

        public override async Task<AgeRange> GetAgeRange(GetAgeRangeRequest request, ServerCallContext context)
        {
            try
            {
                var query = new GetAgeRangeByIdQuery(request.Id);
                var result = await _mediator.Send(query);

                if (result == null)
                    throw new RpcException(new Status(StatusCode.NotFound, $"AgeRange with ID {request.Id} not found."));

                return result;
            }
            catch (Exception ex)
            {
                throw new RpcException(new Status(StatusCode.Internal, $"GetAgeRange failed: {ex.Message}"));
            }
        }

        public override async Task<AgeRange> UpdateAgeRange(UpdateAgeRangeRequest request, ServerCallContext context)
        {
            try
            {
                var command = new UpdateAgeRangeCommand
                {
                    Id = request.Id,
                    AgeRangeLabel = request.AgeRangeLabel,
                    MinAge = request.MinAge,
                    MaxAge = request.MaxAge,
                };

                var result = await _mediator.Send(command);
                return result;
            }
            catch (Exception ex)
            {
                throw new RpcException(new Status(StatusCode.Internal, $"UpdateAgeRange failed: {ex.Message}"));
            }
        }

        public override async Task<Empty> DeleteAgeRange(DeleteAgeRangeRequest request, ServerCallContext context)
        {
            try
            {
                var command = new DeleteAgeRangeCommand { Id = request.Id };
                await _mediator.Send(command);

                return new Empty();
            }
            catch (Exception ex)
            {
                throw new RpcException(new Status(StatusCode.Internal, $"DeleteAgeRange failed: {ex.Message}"));
            }
        }

        public override async Task<AgeRangeList> ListAgeRanges(Empty request, ServerCallContext context)
        {
            try
            {
                var result = await _mediator.Send(new GetAgeRangeListQuery());
                var list = new AgeRangeList();
                list.Ageranges.AddRange(result.Select(AgeRange => new AgeRange
                {
                    Id = AgeRange.Id,
                    AgeRangeLabel = AgeRange.AgeRangeLabel,
                    MinAge = AgeRange.MinAge,
                    MaxAge = AgeRange.MaxAge,
                }));
                return list;
            }
            catch (Exception ex)
            {
                throw new RpcException(new Status(StatusCode.Internal, $"ListAgeRanges failed: {ex.Message}"));
            }
        }
    }
}