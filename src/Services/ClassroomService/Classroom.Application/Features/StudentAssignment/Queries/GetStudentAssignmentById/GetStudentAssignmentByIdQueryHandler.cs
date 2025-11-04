using Classroom.Application.Common.Interfaces;
using Classroom.Application.Extensions.Mapping;
using Classroom.Application.Specifications.StudentAssignment;
using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Protos.Classroom;

namespace Classroom.Application.Features.StudentAssignment.Queries.GetStudentAssignmentById
{
    public class GetStudentAssignmentByIdQueryHandler : IRequestHandler<GetStudentAssignmentByIdQuery, GrpcStudentAssignmentResponse>
    {
        private readonly ILogger<GetStudentAssignmentByIdQueryHandler> _logger;
        private readonly IClassroomUnitOfWork _unitOfWork;

        public GetStudentAssignmentByIdQueryHandler(
            IClassroomUnitOfWork unitOfWork,
            ILogger<GetStudentAssignmentByIdQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<GrpcStudentAssignmentResponse> Handle(GetStudentAssignmentByIdQuery request, CancellationToken cancellationToken)
        {
            var spec = new GetStudentAssignmentByIdSpecification(request.Id);
            var studentAssignment = await _unitOfWork.StudentAssignments
                .FirstOrDefaultAsync(spec, cancellationToken);
            if (studentAssignment == null)
            {
                _logger.LogWarning("StudentAssignment with Id: {Id} not found", request.Id);
                throw new KeyNotFoundException($"StudentAssignment with Id {request.Id} not found.");
            }

            return studentAssignment.ToGprcStudentAssignmentResponse();
        }
    }
}
