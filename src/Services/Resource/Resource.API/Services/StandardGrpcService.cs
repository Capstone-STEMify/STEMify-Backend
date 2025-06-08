using Grpc.Core;
using MediatR;
using Resource.Application.Commands.Standard;
using Resource.Application.Queries.Standard;
using Shared.Protos.Resource;
using Google.Protobuf.WellKnownTypes;

namespace Resource.API.Services
{
    public class StandardGrpcService : StandardService.StandardServiceBase
    {
        private readonly IMediator _mediator;

        public StandardGrpcService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public override async Task<Standard> CreateStandard(CreateStandardRequest request, ServerCallContext context)
        {
            try
            {
                var command = new CreateStandardCommand
                {
                    StandardName = request.StandardName,
                };

                var result = await _mediator.Send(command);
                return result;
            }
            catch (Exception ex)
            {
                throw new RpcException(new Status(StatusCode.Internal, $"CreateStandard failed: {ex.Message}"));
            }
        }

        public override async Task<Standard> GetStandard(GetStandardRequest request, ServerCallContext context)
        {
            try
            {
                var query = new GetStandardByIdQuery(request.Id);
                var result = await _mediator.Send(query);

                if (result == null)
                    throw new RpcException(new Status(StatusCode.NotFound, $"Standard with ID {request.Id} not found."));

                return result;
            }
            catch (Exception ex)
            {
                throw new RpcException(new Status(StatusCode.Internal, $"GetStandard failed: {ex.Message}"));
            }
        }

        public override async Task<Standard> UpdateStandard(UpdateStandardRequest request, ServerCallContext context)
        {
            try
            {
                var command = new UpdateStandardCommand
                {
                    Id = request.Id,
                    StandardName = request.StandardName
                };

                var result = await _mediator.Send(command);
                return result;
            }
            catch (Exception ex)
            {
                throw new RpcException(new Status(StatusCode.Internal, $"UpdateStandard failed: {ex.Message}"));
            }
        }

        public override async Task<Empty> DeleteStandard(DeleteStandardRequest request, ServerCallContext context)
        {
            try
            {
                var command = new DeleteStandardCommand { Id = request.Id };
                await _mediator.Send(command);

                return new Empty();
            }
            catch (Exception ex)
            {
                throw new RpcException(new Status(StatusCode.Internal, $"DeleteStandard failed: {ex.Message}"));
            }
        }

        public override async Task<StandardList> ListStandards(Empty request, ServerCallContext context)
        {
            try
            {
                var result = await _mediator.Send(new GetStandardListQuery());
                var list = new StandardList();
                list.Standards.AddRange(result.Select(Standard => new Standard
                {
                    Id = Standard.Id,
                    StandardName = Standard.StandardName
                }));
                return list;
            }
            catch (Exception ex)
            {
                throw new RpcException(new Status(StatusCode.Internal, $"ListStandards failed: {ex.Message}"));
            }
        }
    }
}