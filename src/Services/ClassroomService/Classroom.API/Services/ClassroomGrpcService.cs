
using Classroom.Application.Extensions.Mapping;
using Classroom.Application.Features.Classrooms.Commands.CreateClassroom;
using Classroom.Application.Features.Classrooms.Commands.DeleteClassroom;
using Classroom.Application.Features.Classrooms.Queries.GetClassroomById;
using Classroom.Application.Queries.Classrooms;
using Classroom.Application.Specifications.Classrooms;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using MediatR;
using Shared.Protos.Classroom;
using Enum = System.Enum;

namespace Classroom.API.Services
{
    public class ClassroomGrpcService : GrpcClassroom.GrpcClassroomBase
    {
        private readonly IMediator _mediator;
        public ClassroomGrpcService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public override async Task<GrpcPagedClassroomsResponse> GetPagedClassrooms(GetClassroomsRequest request, ServerCallContext context)
        {
            // Map request gRPC → domain params
            var queryParams = request.ToClassroomParams();

            var result = await _mediator.Send(new GetClassroomListQuery(queryParams));

            // Map result domain → gRPC
            var response = new GrpcPagedClassroomsResponse
            {
                PageNumber = result.PageNumber,
                PageSize = result.PageSize,
                TotalCount = result.TotalCount,
                TotalPages = result.TotalPages
            };
            response.Classrooms.AddRange(result.Items.Select(c => c.ToGrpcClassroomModel()));

            return response;
        }

        public override async Task<GrpcClassroomResponse> GetClassroomById(GetClassroomRequest request, ServerCallContext context)
        {
            var result = await _mediator.Send(new GetClassroomByIdQuery(request.Id));
            // Map result domain → gRPC
            var response = new GrpcClassroomResponse
            {
                Classroom = result.ToGrpcClassroomModel()
            };

            return response;
        }

        public override async Task<GrpcClassroomResponse> CreateClassroom(CreateClassroomRequest request, ServerCallContext context)
        {
            // Map request gRPC → domain model
            var createClassroomModel = request.ToCreateClassroomModel();
            var result = await _mediator.Send(new CreateClassroomCommand(createClassroomModel));
            // Map result domain → gRPC
            var response = new GrpcClassroomResponse
            {
                Classroom = result.ToGrpcClassroomModel()
            };
            return response;
        }

        public override async Task<GrpcClassroomResponse> UpdateClassroom(UpdateClassroomRequest request, ServerCallContext context)
        {
            // Map request gRPC → domain model
            var command = request.ToUpdateClassroomCommand();
            var result = await _mediator.Send(command);
            // Map result domain → gRPC
            var response = new GrpcClassroomResponse
            {
                Classroom = result.ToGrpcClassroomModel()
            };
            return response;
        }

        public override async Task<DeleteClassroomResponse> DeleteClassroom(DeleteClassroomRequest request, ServerCallContext context)
        {
            // Map request gRPC → domain model
            var command = new DeleteClassroomCommand(request.Id);
            var result = await _mediator.Send(command);
            
            var response = new DeleteClassroomResponse
            {
                Success = result
            };
            return response;
        }
    }
}
