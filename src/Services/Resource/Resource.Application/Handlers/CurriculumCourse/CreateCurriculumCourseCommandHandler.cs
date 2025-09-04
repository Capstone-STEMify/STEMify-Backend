using MediatR;
using Resource.Application.Commands.CurriculumCourse;
using Resource.Application.Common.Interfaces;
using Shared.Exceptions;

namespace Resource.Application.Handlers.CurriculumCourse
{
    public class CreateCurriculumCourseCommandHandler : IRequestHandler<CreateCurriculumCourseCommand>
    {
        private readonly IResourceUnitOfWork _unitOfWork;
        public CreateCurriculumCourseCommandHandler(
            IResourceUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task Handle(CreateCurriculumCourseCommand request, CancellationToken cancellationToken)
        {
            if((await _unitOfWork.Curriculums.AnyAsync(c => c.Id == request.CurriculumId, cancellationToken)) == false)
            {
                throw new NotFoundException($"Curriculum with ID '{request.CurriculumId}' does not exist.");
            }

            if ((await _unitOfWork.Courses.AnyAsync(c => c.Id == request.CourseId, cancellationToken)) == false)
            {
                throw new NotFoundException($"Course with ID '{request.CourseId}' does not exist.");
            }

            if((await _unitOfWork.CurriculumCourses.AnyAsync(cc => cc.CurriculumId == request.CurriculumId && cc.CourseId == request.CourseId, cancellationToken)))
            {
                throw new InvalidOperationException($"Course with ID '{request.CourseId}' is already associated with Curriculum ID '{request.CurriculumId}'.");
            }

            await _unitOfWork.CurriculumCourses.AddAsync(new Domain.Entities.CurriculumCourse
            {
                CurriculumId = request.CurriculumId,
                CourseId = request.CourseId
            }, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
