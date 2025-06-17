using Classroom.Application.Common.Interfaces;
using Classroom.Application.Extensions.Mapping;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Classroom.Application.Features.Students.Commands
{
    public class CreateStudentCommandHandler : IRequestHandler<CreateStudentCommand, Guid>
    {
        private readonly IClassroomUnitOfWork _unitOfWork;
        private readonly ILogger<CreateStudentCommandHandler> _logger;

        public CreateStudentCommandHandler(
            IClassroomUnitOfWork unitOfWork,
            ILogger<CreateStudentCommandHandler> logger
        )
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<Guid> Handle(
            CreateStudentCommand request,
            CancellationToken cancellationToken
        )
        {
            _logger.LogInformation("Handling CreateStudentCommand for StudentId: {Id}", request.Id);
            await _unitOfWork.Students.AddAsync(request.ToStudentEntity(), cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Successfully created student: {Id}", request.Id);
            return request.Id;
        }
    }
}
