using Classroom.Application.Extensions.Mapping;
using Classroom.Application.Features.Enrollments.Commands.DeleteEnrollment;
using Classroom.Application.Features.Enrollments.Queries.GetEnrollmentList;
using Grpc.Core;
using MediatR;
using Shared.Protos.Enrollment;

namespace Classroom.API.Services
{
    public class EnrollmentGrpcService : GrpcEnrollment.GrpcEnrollmentBase
    {
        private readonly IMediator _mediator;

        public EnrollmentGrpcService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public override async Task<GrpcPagedEnrollmentsResponse> GetPagedEnrollments(
            GetEnrollmentsRequest request,
            ServerCallContext context
        )
        {
            // Map request gRPC → domain params
            var queryParams = request.ToEnrollmentParams();

            var result = await _mediator.Send(new GetEnrollmentListQuery(queryParams));

            // Map result domain → gRPC
            var response = new GrpcPagedEnrollmentsResponse
            {
                PageNumber = result.PageNumber,
                PageSize = result.PageSize,
                TotalCount = result.TotalCount,
                TotalPages = result.TotalPages,
            };
            response.Enrollments.AddRange(result.Items.Select(e => e.ToGrpcEnrollmentModel()));

            return response;
        }

        public override async Task<GrpcEnrollmentResponse> CreateEnrollment(
            CreateEnrollmentRequest request,
            ServerCallContext context
        )
        {
            // Map request gRPC → domain model
            var command = request.ToCreatEnrollmentCommand();
            var result = await _mediator.Send(command);
            // Map result domain → gRPC
            var response = new GrpcEnrollmentResponse
            {
                Enrollment = result.ToGrpcEnrollmentModel(),
            };
            return response;
        }

        public override async Task<DeleteEnrollmentResponse> DeleteEnrollment(
            DeleteEnrollmentRequest request,
            ServerCallContext context
        )
        {
            // Map request gRPC → domain model
            var command = new DeleteEnrollmentCommand(request.Id);
            var result = await _mediator.Send(command);

            var response = new DeleteEnrollmentResponse { Success = result };
            return response;
        }
    }
}
