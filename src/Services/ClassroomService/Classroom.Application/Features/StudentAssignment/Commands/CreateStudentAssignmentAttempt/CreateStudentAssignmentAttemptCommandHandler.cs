using Classroom.Application.Common.Interfaces;
using Classroom.Application.Features.StudentAssignment.Queries.GetAssignmentAttemptById;
using Classroom.Application.Specifications.StudentAssignment;
using Classroom.Domain.Entities;
using Classroom.Domain.Enums;
using Contracts.Abstractions.Services;
using MediatR;
using Microsoft.Extensions.Logging;
using Shared.DTOs.Cloudinary;
using Shared.Protos.Classroom;

namespace Classroom.Application.Features.StudentAssignment.Commands.CreateStudentAssignmentAttempt
{
    public class CreateStudentAssignmentAttemptCommandHandler : IRequestHandler<CreateStudentAssignmentAttemptCommand, GrpcAssignmentAttemptResponse>
    {
        private readonly IClassroomUnitOfWork _unitOfWork;
        private readonly ILogger<CreateStudentAssignmentAttemptCommandHandler> _logger;
        private readonly ICloudinaryService _cloudinaryService;
        private readonly IMediator _mediator;

        public CreateStudentAssignmentAttemptCommandHandler(
            IClassroomUnitOfWork unitOfWork,
            ICloudinaryService cloudinaryService,
            IMediator mediator,
            ILogger<CreateStudentAssignmentAttemptCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _cloudinaryService = cloudinaryService;
            _logger = logger;
            _mediator = mediator;
        }

        public async Task<GrpcAssignmentAttemptResponse> Handle(CreateStudentAssignmentAttemptCommand request, CancellationToken cancellationToken)
        {
            var spec = new GetStudentAssignmentByIdSpecification(request.StudentAssignmentId);
            var studentAssignment = await _unitOfWork.StudentAssignments.FirstOrDefaultAsync(spec, cancellationToken);
            if (studentAssignment == null)
            {
                _logger.LogWarning("StudentAssignment with Id: {Id} not found", request.StudentAssignmentId);
                throw new KeyNotFoundException($"StudentAssignment with Id {request.StudentAssignmentId} not found.");
            }
            if (studentAssignment.MaxAttemptAllowed.HasValue &&
                studentAssignment.AttemptCount >= studentAssignment.MaxAttemptAllowed.Value)
            {
                _logger.LogWarning("Maximum attempts reached for StudentAssignmentId: {StudentAssignmentId}", request.StudentAssignmentId);
                throw new InvalidOperationException("Maximum attempts reached for this assignment.");
            }

            if (studentAssignment.DueDate.HasValue && studentAssignment.DueDate.Value < DateTime.UtcNow)
            {
                studentAssignment.Status = StudentAssignmentStatus.Expired;
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                throw new InvalidOperationException("Assignment has expired.");
            }

            var assignmentQuestionAttempts = new List<AssignmentQuestionAttempt>();
            if (request.AssignmentQuestionAttempts != null)
            {
                foreach (var q in request.AssignmentQuestionAttempts)
                {
                    string? answerFileUrl = null;

                    if (q.AnswerFile != null && q.AnswerFile.Length > 0)
                    {
                        var uploadRequest = new UploadDocumentBytesRequest
                        {
                            FileBytes = q.AnswerFile,
                            FileName = $"{request.StudentAssignmentId}-{q.AssignmentQuestionId}-{Guid.NewGuid()}",
                        };

                        var uploadResult = await _cloudinaryService.UploadDocumentAsync(uploadRequest);
                        if (uploadResult != null)
                        {
                            answerFileUrl = uploadResult.AssetUrl;
                        }
                    }

                    assignmentQuestionAttempts.Add(new AssignmentQuestionAttempt
                    {
                        AssignmentQuestionId = q.AssignmentQuestionId,
                        AnswerText = q.AnswerText,
                        AnswerFileUrl = answerFileUrl,
                        Points = 0
                    });
                }
            }

            var assignmentAttempt = new Domain.Entities.AssignmentAttempt
            {
                StudentAssignmentId = request.StudentAssignmentId,
                Status = Domain.Enums.AssignmentAttemptStatus.UnderReview,
                AttemptNumber = studentAssignment.AttemptCount + 1,
                TotalScore = 0,
                TeacherId = studentAssignment.StudentSectionProgress?.LessonProgress?.CourseEnrollment?.CurriculumEnrollment?.Classroom?.TeacherId.ToString() ?? string.Empty,
                AssignmentQuestionAttempts = assignmentQuestionAttempts
            };
            await _unitOfWork.AssignmentAttempts.AddAsync(assignmentAttempt, cancellationToken);

            studentAssignment.AttemptCount++;
            studentAssignment.Status = Domain.Enums.StudentAssignmentStatus.Submitted;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Created new assignment attempt for StudentAssignmentId: {StudentAssignmentId}, AttemptNumber: {AttemptNumber}",
                request.StudentAssignmentId, assignmentAttempt.AttemptNumber);

            var query = new GetAssignmentAttemptByIdQuery { Id = assignmentAttempt.Id };
            return await _mediator.Send(query, cancellationToken);
        }
    }
}
