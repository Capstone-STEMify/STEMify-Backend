using Classroom.Application.Extensions.Mapping;
using Classroom.Application.Features.ClassroomResources.Commands.DeleteClassroomResource;
using Classroom.Application.Features.ClassroomResources.Queries.GetClassroomResourceList;
using Classroom.Application.Features.Enrollments.Commands.DeleteEnrollment;
using Grpc.Core;
using MediatR;
using Shared.Protos.Classroom;
using Shared.Protos.Enrollment;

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
        public override async Task<GrpcPagedClassroomResourcesResponse> GetClassroomResources(
            GetClassroomResourcesRequest request,
            ServerCallContext context
        )
        {
            // Map request gRPC → domain params
            var queryParams = request.ToClassroomResourceParams();

            var result = await _mediator.Send(new GetClassroomResourceListQuery(queryParams));

            // Map result domain → gRPC
            var response = new GrpcPagedClassroomResourcesResponse
            {
                PageNumber = result.PageNumber,
                PageSize = result.PageSize,
                TotalCount = result.TotalCount,
                TotalPages = result.TotalPages,
            };
            response.ClassroomResources.AddRange(result.Items.Select(e => e.ToGrpcClassroomResourceModel()));

            return response;
        }
        public override async Task<DeleteClassroomResourceResponse> DeleteClassroomResource(
            DeleteClassroomResourceRequest request,
            ServerCallContext context
        )
        {
            // Map request gRPC → domain model
            var command = new DeleteClassroomResourceCommand(request.Id);
            var result = await _mediator.Send(command);

            var response = new DeleteClassroomResourceResponse { Success = result };
            return response;
        }
    }
}
