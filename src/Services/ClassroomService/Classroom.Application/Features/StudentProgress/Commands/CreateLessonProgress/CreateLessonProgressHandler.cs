
using Classroom.Application.Common.Interfaces;
using Classroom.Application.Common.Interfaces.Grpc;
using Classroom.Application.Features.StudentProgress.Commands.CreateSectionProgress;
using Classroom.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Classroom.Application.Features.StudentProgress.Commands.CreateLessonProgress
{
    public class CreateLessonProgressHandler : IRequestHandler<CreateLessonProgressCommand, Unit>
    {
        private readonly IClassroomUnitOfWork _unitOfWork;
        private readonly ILogger<CreateLessonProgressHandler> _logger;
        private readonly IMediator _mediator;
        private readonly IGrpcLessonClient _grpcLessonClient;
        public CreateLessonProgressHandler(
            IClassroomUnitOfWork unitOfWork,
            ILogger<CreateLessonProgressHandler> logger,
            IMediator mediator,
            IGrpcLessonClient grpcLessonClient)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _mediator = mediator;
            _grpcLessonClient = grpcLessonClient;
        }
        public async Task<Unit> Handle(CreateLessonProgressCommand request, CancellationToken cancellationToken)
        {
            var lessonProgress = new StudentLessonProgress
            {
                EnrollmentId = request.CourseEnrollmentId,
                LessonId = request.LessonId,
                Status = request.Status
            };
            await _unitOfWork.LessonProgress.AddAsync(lessonProgress, cancellationToken);
            _logger.LogInformation("Created lesson progress for LessonId: {LessonId}, EnrollmentId: {EnrollmentId}, Status: {Status}",
                request.LessonId, request.CourseEnrollmentId, request.Status);
            await _unitOfWork.SaveChangesAsync(cancellationToken);


            // get section IDs for the lesson from the gRPC service
            var sectionIds = (
                await _grpcLessonClient.GetLessonByIdAsync(request.LessonId)
            ).SectionIds;

            // Add section progress for each section in the lesson
            //await Parallel.ForEachAsync(sectionIds, cancellationToken, async (sectionId, ct) =>
            //{
            //    var createSectionProgressCommand = new CreateSectionProgressCommand
            //    {
            //        StudentLessonProgressId = lessonProgress.Id,
            //        SectionId = sectionId,
            //        Status = request.Status,
            //    };

            //    await _mediator.Send(createSectionProgressCommand, ct);
            //});

            foreach (var sectionId in sectionIds)
            {
                var createSectionProgressCommand = new CreateSectionProgressCommand
                {
                    StudentLessonProgressId = lessonProgress.Id,
                    SectionId = sectionId,
                    Status = request.Status,
                };
                await _mediator.Send(createSectionProgressCommand);
            }
            return Unit.Value;
        }
    }
}
