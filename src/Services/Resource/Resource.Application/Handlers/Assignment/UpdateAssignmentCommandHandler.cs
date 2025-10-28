using MediatR;
using Resource.Application.Commands.Assignment;
using Resource.Application.Common.Interfaces;
using Shared.Protos.Resource;

namespace Resource.Application.Handlers.Assignment
{
    public class UpdateAssignmentsCommandHandler
        : IRequestHandler<UpdateAssignmentsCommand, GrpcAssignmentModel>
    {
        private readonly IResourceUnitOfWork _unitOfWork;

        public UpdateAssignmentsCommandHandler(IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<GrpcAssignmentModel> Handle(UpdateAssignmentsCommand request, CancellationToken cancellationToken)
        {
            var assignment = await _unitOfWork.Assignments.FindByIdAsync(request.Id, cancellationToken);
            if (assignment == null)
                throw new KeyNotFoundException($"Assignment with ID {request.Id} not found.");

            var existingQuestions = (await _unitOfWork.AssignmentQuestions.FindAsync(q => q.AssignmentId == request.Id, cancellationToken))
                                        .ToList();

            assignment.AssignmentQuestions = existingQuestions;

            if (request.SectionId.HasValue)
            {
                var section = await _unitOfWork.Sections.FindByIdAsync(request.SectionId.Value, cancellationToken);
                if (section == null)
                    throw new KeyNotFoundException($"Section with ID {request.SectionId} not found.");

                assignment.SectionId = request.SectionId.Value;
            }

            if (request.PassingScore.HasValue)
                assignment.PassingScore = request.PassingScore.Value;

            if (request.DurationDays.HasValue)
                assignment.DurationDays = request.DurationDays;

            var incomingIds = new HashSet<int>();
            var response = new GrpcAssignmentModel
            {
                Id = assignment.Id,
                SectionId = assignment.SectionId,
                PassingScore = (double)assignment.PassingScore,
                DurationDays = assignment.DurationDays,
                TotalScore = (double)assignment.TotalScore
            };

            foreach (var qDto in request.AssignmentQuestions)
            {
                Domain.Entities.AssignmentQuestion questionEntity;

                if (!qDto.Id.HasValue)
                {
                    questionEntity = new Domain.Entities.AssignmentQuestion
                    {
                        AssignmentId = assignment.Id,
                        OrderIndex = qDto.OrderIndex,
                        Content = qDto.Content,
                        Type = qDto.AssignmentQuestionType,
                        Points = qDto.Points
                    };

                    await _unitOfWork.AssignmentQuestions.AddAsync(questionEntity, cancellationToken);
                }
                else
                {
                    questionEntity = assignment.AssignmentQuestions.FirstOrDefault(x => x.Id == qDto.Id.Value)
                                     ?? throw new KeyNotFoundException($"Assignment question with ID {qDto.Id.Value} not found.");

                    questionEntity.Content = qDto.Content;
                    questionEntity.OrderIndex = qDto.OrderIndex;
                    questionEntity.Points = qDto.Points;
                    questionEntity.Type = qDto.AssignmentQuestionType;

                    await _unitOfWork.AssignmentQuestions.UpdateAsync(questionEntity, cancellationToken);
                    incomingIds.Add(qDto.Id.Value);
                }

                var questionResponse = new GrpcAssignmentQuestionModel
                {
                    Id = questionEntity.Id,
                    OrderIndex = questionEntity.OrderIndex,
                    Content = questionEntity.Content,
                    Type = questionEntity.Type.ToString(),
                    Points = (double)questionEntity.Points
                };
                response.Questions.Add(questionResponse);
            }

            var toDelete = assignment.AssignmentQuestions
                .Where(q => !incomingIds.Contains(q.Id))
                .ToList();

            if (toDelete.Any())
            {
                foreach (var del in toDelete)
                    await _unitOfWork.AssignmentQuestions.DeleteAsync(del, cancellationToken);
            }

            await _unitOfWork.Assignments.UpdateAsync(assignment, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return response;
        }
    }
}