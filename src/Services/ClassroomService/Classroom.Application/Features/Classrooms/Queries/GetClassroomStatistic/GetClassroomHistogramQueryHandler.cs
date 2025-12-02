using Classroom.Application.Common.Interfaces;
using DnsClient.Internal;
using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Protos.Classroom;

namespace Classroom.Application.Features.Classrooms.Queries.GetClassroomStatistic
{
    public class GetClassroomHistogramQueryHandler : IRequestHandler<GetClassroomHistogramQuery, GrpcStudentScoreHistogramResponse>
    {
        private readonly IClassroomUnitOfWork _unitOfWork;
        private readonly ILogger<GetClassroomHistogramQueryHandler> _logger;
        public GetClassroomHistogramQueryHandler(
            IClassroomUnitOfWork unitOfWork,
            ILogger<GetClassroomHistogramQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }
        public Task<GrpcStudentScoreHistogramResponse> Handle(GetClassroomHistogramQuery request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
