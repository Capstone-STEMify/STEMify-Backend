using Classroom.Application.Extensions.Mapping;
using Classroom.Application.Queries.Classrooms;
using Grpc.Core;
using MediatR;
using Shared.Protos.Classroom;

namespace Classroom.API.Services
{
    public class ClassroomResourceGrpcService : GrpcClassroomResource.GrpcClassroomResourceBase
    {
        private readonly IMediator _mediator;

        public ClassroomResourceGrpcService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public override async Task<GrpcClassroomResourceResponse> CreateClassroomResource(
            CreateClassroomResourceRequest request,
            ServerCallContext context
        )
        {
            // Map request gRPC → domain model
            var command = request.ToCreateClassroomResourceCommand();
            var result = await _mediator.Send(command);
            // Map result domain → gRPC
            var response = new GrpcClassroomResourceResponse { ClassroomResource = result.ToGrpcClassroomResourceModel() };
            return response;
        }
    }
}
