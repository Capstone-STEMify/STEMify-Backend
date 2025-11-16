using Classroom.Application.Common.Interfaces;
using Classroom.Application.Common.Interfaces.Grpc;
using Classroom.Domain.Enums;
using MediatR;
using Shared.Protos.Classroom;

namespace Classroom.Application.Features.Classrooms.Queries.GetClassroomStatistic
{
    public class GetClassroomStatisticQueryHandler :
        IRequestHandler<GetClassroomStatisticQuery, GrpcClassroomStatisticResponse>
    {
        private readonly IClassroomUnitOfWork _unitOfWork;
        private readonly IGrpcAssignmentClient _grpcAssignmentClient;
        private readonly IGrpcUserClient _grpcUserClient;

        public GetClassroomStatisticQueryHandler(
            IClassroomUnitOfWork unitOfWork,
            IGrpcAssignmentClient grpcAssignmentClient,
            IGrpcUserClient grpcUserClient)
        {
            _unitOfWork = unitOfWork;
            _grpcAssignmentClient = grpcAssignmentClient;
            _grpcUserClient = grpcUserClient;
        }

        public async Task<GrpcClassroomStatisticResponse> Handle(GetClassroomStatisticQuery request, CancellationToken cancellationToken)
        {
            var spec = new Specifications.CurriculumEnrollments.GetCurriculumEnrollmentByClassroomIdSpecification(request.ClassroomId);
            var curriculumEnrollments = await _unitOfWork.CurriculumEnrollments
                .GetAllAsync(spec, cancellationToken);

            if (curriculumEnrollments == null || !curriculumEnrollments.Any())
            {
                return new GrpcClassroomStatisticResponse
                {
                    QuizStatistic = new GrpcQuizStatistic { AverageScore = 0, Submissions = 0, PassRate = 0 },
                    AssignmentStatistic = new GrpcAssignmentStatistic { AverageScore = 0, Submissions = 0, PassRate = 0 }
                };
            }

            var studentQuizzes = curriculumEnrollments
                .SelectMany(ce => ce.CourseEnrollments)
                .SelectMany(co => co.LessonProgress)
                .SelectMany(lp => lp.SectionProgress)
                .Select(sp => sp.StudentQuiz)
                .Where(sq => sq != null)
                .ToList();

            var studentAssignments = curriculumEnrollments
                .SelectMany(ce => ce.CourseEnrollments)
                .SelectMany(co => co.LessonProgress)
                .SelectMany(lp => lp.SectionProgress)
                .Select(sp => sp.StudentAssignment)
                .Where(sa => sa != null)
                .ToList();

            // Quiz statistics (classroom-level aggregate)
            var quizSubmissions = studentQuizzes.Count(sq => sq!.QuizAttempts != null && sq.QuizAttempts.Any());
            var quizAverage = studentQuizzes.Any() ? (double?)(studentQuizzes.Average(sq => (double?)sq!.FinalScore)) ?? 0 : 0;
            var quizPassCount = studentQuizzes.Count(sq => sq!.Status == StudentQuizStatus.Passed);
            var quizPassRate = quizSubmissions == 0 ? 0 : (double)quizPassCount / quizSubmissions * 100;

            // Assignment statistics (classroom-level aggregate)
            var assignmentSubmissions = studentAssignments.Count(sa => sa!.AssignmentAttempts != null && sa.AssignmentAttempts.Any());
            var assignmentAverage = studentAssignments.Any() ? (double?)(studentAssignments.Average(sa => (double?)sa!.FinalScore)) ?? 0 : 0;
            var assignmentPassCount = studentAssignments.Count(sa => sa!.Status == StudentAssignmentStatus.Passed);
            var assignmentPassRate = assignmentSubmissions == 0 ? 0 : (double)assignmentPassCount / assignmentSubmissions * 100;

            // Ungraded assignments: student assignments that do not have a final score (considered ungraded)
            var ungradedStudentAssignments = studentAssignments
                .Where(sa => sa!.FinalScore == null)
                .ToList();

            var ungradedTasks = ungradedStudentAssignments.Select(async sa =>
            {
                string studentName = "Unknown";
                try
                {
                    if (!string.IsNullOrWhiteSpace(sa!.StudentId))
                    {
                        var user = await _grpcUserClient.GetUserByIdAsync(Guid.Parse(sa.StudentId));
                        studentName = user?.Name ?? "Unknown";
                    }
                }
                catch
                {
                    studentName = "Unknown";
                }

                string assignmentTitle = "Unknown";
                try
                {
                    var assignment = await _grpcAssignmentClient.GetAssignmentByIdAsync(sa!.AssignmentId);
                    assignmentTitle = assignment?.Title ?? "Unknown";
                }
                catch
                {
                    assignmentTitle = "Unknown";
                }

                return new GrpcUngradedAssignment
                {
                    StudentAssignmentId = sa!.Id,
                    StudentName = studentName,
                    AssignmentTitle = assignmentTitle
                };
            });

            var ungradedResults = await Task.WhenAll(ungradedTasks);

            var response = new GrpcClassroomStatisticResponse
            {
                QuizStatistic = new GrpcQuizStatistic
                {
                    AverageScore = quizAverage,
                    Submissions = quizSubmissions,
                    PassRate = quizPassRate
                },
                AssignmentStatistic = new GrpcAssignmentStatistic
                {
                    AverageScore = assignmentAverage,
                    Submissions = assignmentSubmissions,
                    PassRate = assignmentPassRate
                }
            };

            response.UngradedAssignments.AddRange(ungradedResults);

            return response;
        }
    }
}