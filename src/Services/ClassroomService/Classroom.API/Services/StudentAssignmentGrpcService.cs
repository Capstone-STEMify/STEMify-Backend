using Classroom.Application.Features.StudentAssignment.Queries.GetStudentAssignmentById;
using Grpc.Core;
using MediatR;
using Shared.Protos.Classroom;

namespace Classroom.API.Services
{
    public class StudentAssignmentGrpcService : GrpcStudentAssignment.GrpcStudentAssignmentBase
    {
        private readonly IMediator _mediator;
        public StudentAssignmentGrpcService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public override async Task<GrpcStudentAssignmentResponse> GetStudentAssignmentById(GetStudentAssignmentByIdRequest request, ServerCallContext context)
        {
            var query = new GetStudentAssignmentByIdQuery
            {
                Id = request.Id
            };
            return await _mediator.Send(query);
        }
    }
}
