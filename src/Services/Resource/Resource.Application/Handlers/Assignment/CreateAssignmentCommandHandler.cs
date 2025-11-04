using MediatR;
using Resource.Application.Commands.Assignment;
using Resource.Application.Common.Interfaces;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Assignment
{
    public class CreateAssignmentCommandHandler
        : IRequestHandler<CreateAssignmentCommand, GrpcAssignmentModel>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public CreateAssignmentCommandHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<GrpcAssignmentModel> Handle(CreateAssignmentCommand request, CancellationToken cancellationToken)
        {
            var section = await _unitOfWork.Sections.FindByIdAsync(request.ContentId, cancellationToken);
            if (section == null)
            {
                throw new KeyNotFoundException($"Section with ID {request.ContentId} not found.");
            }

            var assignment = new Domain.Entities.Assignment
            {
                ContentId = request.ContentId,
                PassingScore = request.PassingScore,
                DurationDays = request.DurationDays,
                AssignmentQuestions = request.AssignmentQuestions.Select(q => new Domain.Entities.AssignmentQuestion
                {
                    Type = q.AssignmentQuestionType,
                    Content = q.Content,
                    OrderIndex = q.OrderIndex,
                    Points = q.Points
                }).ToList()
            };

            await _unitOfWork.Assignments.AddAsync(assignment, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var responses = new GrpcAssignmentModel
            {
                Id = assignment.Id,
                ContentId = assignment.ContentId,
                TotalScore = (double)assignment.TotalScore,
                PassingScore = (double)assignment.PassingScore,
                DurationDays = assignment.DurationDays ?? 0,
                Questions =
                {
                    assignment.AssignmentQuestions.Select(q => new GrpcAssignmentQuestionModel
                    {
                        Id = q.Id,
                        Type = q.Type.ToString(),
                        OrderIndex = q.OrderIndex,
                        Points = (double)q.Points,
                        Content = q.Content
                    })
                }
            };

            return responses;
        }
    }
}
