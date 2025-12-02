using MediatR;
using Shared.Protos.Classroom;

namespace Classroom.Application.Features.Classrooms.Queries.GetClassroomStatistic
{
    public class GetClassroomHistogramQuery : IRequest<GrpcStudentScoreHistogramResponse>
    {
        public int ClassroomId { get; set; }
    }
}
