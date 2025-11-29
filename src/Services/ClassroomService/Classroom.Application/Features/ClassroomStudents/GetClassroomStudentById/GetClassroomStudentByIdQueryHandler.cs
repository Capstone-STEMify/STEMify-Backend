using Classroom.Application.Common.Interfaces;
using Classroom.Application.Common.Interfaces.Grpc;
using Classroom.Application.Specifications.Classrooms;
using Classroom.Application.Specifications.CourseEnrollments;
using DnsClient.Internal;
using MediatR;
using Microsoft.Extensions.Logging;
using Shared.Protos.Classroom;

namespace Classroom.Application.Features.ClassroomStudents.GetClassroomStudentById
{
    public class GetClassroomStudentByIdQueryHandler : IRequestHandler<GetClassroomStudentByIdQuery, GrpcClassroomStudentResponse>
    {
        private readonly IClassroomUnitOfWork _unitOfWork;
        private readonly ILogger<GetClassroomStudentByIdQueryHandler> _logger;
        private readonly IGrpcUserClient _grpcUserClient;
        public GetClassroomStudentByIdQueryHandler(
            IClassroomUnitOfWork unitOfWork,
            ILogger<GetClassroomStudentByIdQueryHandler> logger,
            IGrpcUserClient grpcUserClient
            )
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _grpcUserClient = grpcUserClient;
        }

        public async Task<GrpcClassroomStudentResponse> Handle(GetClassroomStudentByIdQuery request, CancellationToken cancellationToken)
        {
            var classroomStudentSpec = new ClassroomStudentSpecification(request.ClassroomId, request.StudentId);
            var classroomStudent = await _unitOfWork.ClassroomStudents.FirstOrDefaultAsync(classroomStudentSpec, cancellationToken);
            if (classroomStudent == null)
            {
                _logger.LogWarning("Classroom student not found. ClassroomId: {ClassroomId}, StudentId: {StudentId}", request.ClassroomId, request.StudentId);
                throw new KeyNotFoundException("Classroom student not found.");
            }

            var student = await _grpcUserClient.GetUserByIdAsync(Guid.Parse(request.StudentId));

            var courseEnrollmentSpec = new GetLatestActiveCourseEnrollmentSpecification(
                // TODO: re-enable when CourseEnrollment has ClassroomId
                //new Guid(request.StudentId.ToString()), classroomStudent.Classroom.CourseId, null, request.ClassroomId);
                new Guid(request.StudentId.ToString()), 1, null, request.ClassroomId);
            var courseEnrollment = await _unitOfWork.CourseEnrollments
                                .FirstOrDefaultAsync(courseEnrollmentSpec, cancellationToken);
            if (courseEnrollment == null)
            {
                return new GrpcClassroomStudentResponse
                {
                    StudentId = request.StudentId,
                    StudentEmail = student.Email,
                    StudentName = student.Name,
                    StudentImageUrl = student.ImageUrl,
                    CourseEnrollmentStatus = "NotEnrolled",
                    AverageAssignmentScore = 0.0,
                    AverageQuizScore = 0.0,
                    TotalAssignmentsSubmitted = 0,
                    TotalQuizzesTaken = 0
                };
            }
            var assignments = courseEnrollment.LessonProgress
                                .SelectMany(lp => lp.SectionProgress)               
                                .Where(sp => sp.StudentAssignment != null)          
                                .Select(sp => sp.StudentAssignment?.FinalScore);     

            double averageAssignmentScore = assignments.Any()
                                            ? (double) assignments.Average()
                                            : 0.0;

            var quizzes = courseEnrollment.LessonProgress
                                .SelectMany(lp => lp.SectionProgress)
                                .Where(sp => sp.StudentQuiz != null)
                                .Select(sp => sp.StudentQuiz?.FinalScore);

            double averageQuizScore = quizzes.Any()
                                            ? (double) quizzes.Average()
                                            : 0.0;

            return new GrpcClassroomStudentResponse
            {
                StudentId = request.StudentId,
                StudentEmail = student.Email,
                StudentName = student.Name,
                StudentImageUrl = student.ImageUrl,
                CourseEnrollmentStatus = courseEnrollment.Status.ToString(),
                AverageAssignmentScore = averageAssignmentScore,
                AverageQuizScore = averageQuizScore,
                TotalAssignmentsSubmitted = assignments != null ? assignments.Count() : 0,
                TotalQuizzesTaken = quizzes != null ? quizzes.Count() : 0
            };
        }
    }
}
